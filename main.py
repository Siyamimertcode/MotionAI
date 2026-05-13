import atexit
import ctypes
import json
import math
import os
import threading
import time
import warnings
from collections import deque
from ctypes import POINTER, cast
from datetime import datetime
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from typing import Any, Dict, Tuple

import cv2
import mss
import mss.tools
import mediapipe as mp
import numpy as np

SCREENSHOT_DIR = Path(r"C:\Users\merta\Pictures\Screenshots")

warnings.filterwarnings(
	"ignore",
	category=UserWarning,
	message=r"SymbolDatabase\.GetPrototype\(\) is deprecated",
)

CONTROL_SERVER_HOST = "127.0.0.1"
CONTROL_SERVER_PORT = 8765
class ControlBridge:
	def __init__(self) -> None:
		self._lock = threading.Lock()
		self._pending: deque[Tuple[str, Any]] = deque()
		self._status: Dict[str, Any] = {
			"volume_enabled": True,
			"brightness_enabled": True,
			"volume_active": False,
			"brightness_active": False,
			"media_next_enabled": True,
			"media_previous_enabled": True,
			"media_next_active": False,
			"media_previous_active": False,
			"presence_detected": False,
			"swipe_blocked": False,
			"last_screenshot": "",
			"message": "",
		}

	def enqueue(self, action: str, payload: Any = None) -> None:
		with self._lock:
			self._pending.append((action, payload))

	def fetch_actions(self) -> list[Tuple[str, Any]]:
		with self._lock:
			actions = list(self._pending)
			self._pending.clear()
		return actions

	def update_status(self, **updates: Any) -> None:
		with self._lock:
			self._status.update(updates)

	def get_status(self) -> Dict[str, Any]:
		with self._lock:
			return dict(self._status)


class ControlRequestHandler(BaseHTTPRequestHandler):
	bridge: ControlBridge | None = None

	def _send_json(self, data: Any, status_code: int = 200) -> None:
		body = json.dumps(data).encode("utf-8")
		self.send_response(status_code)
		self.send_header("Content-Type", "application/json")
		self.send_header("Content-Length", str(len(body)))
		self.end_headers()
		self.wfile.write(body)

	def do_GET(self) -> None:  # noqa: N802 - http.server naming
		if self.path.startswith("/status"):
			if self.bridge is None:
				self.send_error(503, "Control bridge not ready")
				return
			self._send_json(self.bridge.get_status())
			return
		self.send_error(404, "Unknown endpoint")

	def do_POST(self) -> None:  # noqa: N802
		if self.bridge is None:
			self.send_error(503, "Control bridge not ready")
			return
		path = self.path.split("?", 1)[0]
		length = int(self.headers.get("Content-Length", "0") or 0)
		payload: Dict[str, Any] = {}
		if length > 0:
			body = self.rfile.read(length)
			try:
				payload = json.loads(body.decode("utf-8"))
			except json.JSONDecodeError:
				self.send_error(400, "Gecersiz JSON")
				return
		if path == "/control":
			self._handle_control(payload)
			return
		self.send_error(404, "Unknown endpoint")

	def log_message(self, format: str, *args: Any) -> None:  # noqa: D401
		"""Silence default HTTP request logging."""
		return

	def _handle_control(self, payload: Dict[str, Any]) -> None:
		assert self.bridge is not None
		if "toggle_volume" in payload:
			self.bridge.enqueue("toggle_volume")
		if "toggle_brightness" in payload:
			self.bridge.enqueue("toggle_brightness")
		if "volume_enabled" in payload:
			self.bridge.enqueue("set_volume_control", bool(payload["volume_enabled"]))
		if "brightness_enabled" in payload:
			self.bridge.enqueue("set_brightness_control", bool(payload["brightness_enabled"]))
		if "media_next_enabled" in payload:
			self.bridge.enqueue("set_media_next_control", bool(payload["media_next_enabled"]))
		if "media_previous_enabled" in payload:
			self.bridge.enqueue("set_media_previous_control", bool(payload["media_previous_enabled"]))
		if "screenshot_enabled" in payload:
			self.bridge.enqueue("set_screenshot_control", bool(payload["screenshot_enabled"]))
		if payload.get("screenshot"):
			self.bridge.enqueue("request_screenshot")
		self._send_json({"status": "ok"})


def start_control_server(bridge: ControlBridge, host: str, port: int) -> ThreadingHTTPServer:
	handler_cls = ControlRequestHandler
	handler_cls.bridge = bridge
	server = ThreadingHTTPServer((host, port), handler_cls)
	thread = threading.Thread(target=server.serve_forever, daemon=True)
	thread.start()
	return server


control_bridge = ControlBridge()


def capture_screenshot() -> Path:
	SCREENSHOT_DIR.mkdir(parents=True, exist_ok=True)
	timestamp = datetime.now().strftime("%Y%m%d-%%H%M%S")
	filename = SCREENSHOT_DIR / f"screenshot-{timestamp}.png"
	with mss.mss() as sct:
		monitor = sct.monitors[0]
		grab = sct.grab(monitor)
		mss.tools.to_png(grab.rgb, grab.size, output=str(filename))
	return filename


def lock_screen() -> bool:
	try:
		return bool(ctypes.windll.user32.LockWorkStation())  # type: ignore[attr-defined]
	except Exception as exc:
		print(f"Ekran kilitlenemedi: {exc}")
		return False


def is_thumbs_up_gesture(coords: np.ndarray) -> bool:
	"""Detect thumbs-up: thumb pointing up, all other four fingers curled."""
	# Thumb must point upward: tip(4) above IP(3) above MCP(2)
	if not (coords[4][1] < coords[3][1] < coords[2][1]):
		return False
	# All other fingers must be curled: tip below PIP
	for tip_idx, pip_idx in [(8, 6), (12, 10), (16, 14), (20, 18)]:
		if coords[tip_idx][1] <= coords[pip_idx][1]:
			return False
	return True


def are_all_fingers_open(coords: np.ndarray) -> bool:
	"""Detect fully open hand: all five fingers extended."""
	# Thumb extended: tip farther from wrist than IP joint
	thumb_tip_dist = float(np.linalg.norm(coords[4] - coords[0]))
	thumb_ip_dist = float(np.linalg.norm(coords[3] - coords[0]))
	if thumb_tip_dist <= thumb_ip_dist:
		return False
	# Four fingers extended: each tip above (lower y) its PIP joint
	for tip_idx, pip_idx in [(8, 6), (12, 10), (16, 14), (20, 18)]:
		if coords[tip_idx][1] >= coords[pip_idx][1]:
			return False
	return True


try:
	from pycaw.pycaw import AudioUtilities, IAudioEndpointVolume  # type: ignore[attr-defined]
	from comtypes import CLSCTX_ALL, CoInitialize, CoUninitialize  # type: ignore[attr-defined]
except Exception:  # pragma: no cover - optional dependency
	AudioUtilities = None
	IAudioEndpointVolume = None
	CLSCTX_ALL = None
	CoInitialize = None
	CoUninitialize = None

try:
	import screen_brightness_control as sbc  # type: ignore
except Exception:  # pragma: no cover - optional dependency
	sbc = None


class ThumbIndexMeter:
	def __init__(self) -> None:
		self.hands = mp.solutions.hands.Hands(
			static_image_mode=False,
			max_num_hands=2,
			min_detection_confidence=0.7,
			min_tracking_confidence=0.6,
		)
		self.drawing = mp.solutions.drawing_utils
		self.distance_history: Dict[str, deque[float]] = {}
		self.distance_filter: Dict[str, float] = {}
		self.normalized_history: Dict[str, deque[float]] = {}
		self.zero_distance: float | None = None
		self.full_distance: float | None = None
		self._smoothing_alpha = 0.35

	def _apply_lowpass(self, label: str, value: float) -> float:
		previous = self.distance_filter.get(label)
		if previous is None:
			filtered = value
		else:
			filtered = previous + self._smoothing_alpha * (value - previous)
		self.distance_filter[label] = filtered
		return filtered

	def process(self, frame: np.ndarray) -> tuple[np.ndarray, Dict[str, Dict[str, Any]]]:
		rgb_frame = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)
		results = self.hands.process(rgb_frame)
		if not results.multi_hand_landmarks or not results.multi_handedness:
			return frame, {}

		hand_data: Dict[str, Dict[str, Any]] = {}
		h, w, _ = frame.shape
		for hand_landmarks, handedness in zip(results.multi_hand_landmarks, results.multi_handedness):
			label = handedness.classification[0].label  # "Left" veya "Right"
			coords = np.array([(lm.x * w, lm.y * h) for lm in hand_landmarks.landmark], dtype=float)
			thumb_coords = coords[4]
			index_coords = coords[8]
			wrist_coords = coords[0]
			index_mcp = coords[5]
			middle_mcp = coords[9]
			pinky_mcp = coords[17]
			middle_tip = coords[12]
			raw_distance = float(np.linalg.norm(thumb_coords - index_coords))

			history = self.distance_history.setdefault(label, deque(maxlen=6))
			history.append(raw_distance)
			distance_window_avg = float(np.mean(history))
			smoothed_distance = self._apply_lowpass(label, distance_window_avg)

			palm_width = float(np.linalg.norm(index_mcp - pinky_mcp))
			finger_reach = float(np.linalg.norm(index_coords - wrist_coords))
			middle_reach = float(np.linalg.norm(middle_tip - wrist_coords))
			reference_length = max(palm_width, finger_reach, middle_reach, 1.0)
			normalized_distance = smoothed_distance / reference_length

			norm_history = self.normalized_history.setdefault(label, deque(maxlen=18))
			norm_history.append(normalized_distance)
			if len(norm_history) > 1:
				norm_std = float(np.std(norm_history))
			else:
				norm_std = 0.0
			stability = max(0.0, 1.0 - min(norm_std / 0.12, 1.0))

			thumb_pos = tuple(int(v) for v in thumb_coords)
			index_pos = tuple(int(v) for v in index_coords)
			center_pos = tuple(int(v) for v in ((thumb_coords + index_coords) / 2))

			cv2.circle(frame, thumb_pos, 8, (0, 255, 0), -1)
			cv2.circle(frame, index_pos, 8, (0, 255, 0), -1)
			cv2.line(frame, thumb_pos, index_pos, (0, 255, 255), 2)

			self.drawing.draw_landmarks(
				frame,
				hand_landmarks,
				mp.solutions.hands.HAND_CONNECTIONS,
				landmark_drawing_spec=mp.solutions.drawing_styles.get_default_hand_landmarks_style(),
				connection_drawing_spec=mp.solutions.drawing_styles.get_default_hand_connections_style(),
			)

			hand_data[label] = {
				"distance": smoothed_distance,
				"raw_distance": raw_distance,
				"normalized_distance": normalized_distance,
				"stability": stability,
				"reference_length": reference_length,
				"thumb": thumb_pos,
				"index": index_pos,
				"center": center_pos,
				"landmarks": coords,
			}

		return frame, hand_data

	def map_to_percent(self, distance: float) -> int:
		if self.zero_distance is None or self.full_distance is None:
			zero = 40.0
			full = 220.0
		else:
			zero = self.zero_distance
			full = self.full_distance

		if math.isclose(zero, full):
			return 0

		percent = np.interp(distance, [zero, full], [0, 100])
		return int(np.clip(round(percent), 0, 100))


class SystemController:
	"""Maps left/right hand openness to system volume and brightness."""

	def __init__(self) -> None:
		self.enable_volume = True
		self.enable_brightness = True
		self.enable_media_next = True
		self.enable_media_previous = True
		self.enable_screenshot = True
		self.last_volume: int | None = None
		self.last_brightness: int | None = None
		self._volume_endpoint = None
		self._com_initialized = False
		self._warned_volume = False
		self._warned_brightness = False
		self._warned_media = False
		if CoUninitialize is not None:
			atexit.register(self._cleanup_com)

	def toggle_volume(self) -> None:
		self.enable_volume = not self.enable_volume
		state = "acildi" if self.enable_volume else "kapandi"
		print(f"Ses kontrolu {state}.")

	def set_volume_enabled(self, enabled: bool) -> None:
		if self.enable_volume == enabled:
			return
		self.enable_volume = enabled
		state = "acildi" if enabled else "kapandi"
		print(f"Ses kontrolu {state} (uzaktan).")

	def toggle_brightness(self) -> None:
		self.enable_brightness = not self.enable_brightness
		state = "acildi" if self.enable_brightness else "kapandi"
		print(f"Parlaklik kontrolu {state}.")

	def set_brightness_enabled(self, enabled: bool) -> None:
		if self.enable_brightness == enabled:
			return
		self.enable_brightness = enabled
		state = "acildi" if enabled else "kapandi"
		print(f"Parlaklik kontrolu {state} (uzaktan).")

	def set_media_next_enabled(self, enabled: bool) -> None:
		if self.enable_media_next == enabled:
			return
		self.enable_media_next = enabled
		state = "acildi" if enabled else "kapandi"
		print(f"Medya ileri algi {state} (uzaktan).")

	def set_media_previous_enabled(self, enabled: bool) -> None:
		if self.enable_media_previous == enabled:
			return
		self.enable_media_previous = enabled
		state = "acildi" if enabled else "kapandi"
		print(f"Medya geri algi {state} (uzaktan).")

	def set_screenshot_enabled(self, enabled: bool) -> None:
		if self.enable_screenshot == enabled:
			return
		self.enable_screenshot = enabled
		state = "acildi" if enabled else "kapandi"
		print(f"Ekran goruntusu algilama {state} (uzaktan).")

	def status_text(self) -> str:
		volume_state = "Acik" if self.enable_volume else "Kapali"
		brightness_state = "Acik" if self.enable_brightness else "Kapali"
		media_next_state = "Acik" if self.enable_media_next else "Kapali"
		media_prev_state = "Acik" if self.enable_media_previous else "Kapali"
		screenshot_state = "Acik" if self.enable_screenshot else "Kapali"
		return (
			f"Ses: {volume_state} | Parlaklik: {brightness_state} | "
			f"Medya ileri: {media_next_state} | Medya geri: {media_prev_state} | "
			f"Ekran gor: {screenshot_state}"
		)

	def update(self, percents: Dict[str, int], active: bool) -> None:
		if not active:
			self.last_volume = None
			self.last_brightness = None
			return

		if self.enable_volume:
			volume_percent = percents.get("Left")
			if volume_percent is not None:
				self._apply_volume(volume_percent)
			else:
				self.last_volume = None

		if self.enable_brightness:
			brightness_percent = percents.get("Right")
			if brightness_percent is not None:
				self._apply_brightness(brightness_percent)
			else:
				self.last_brightness = None

	def _apply_volume(self, percent: int) -> None:
		if AudioUtilities is None or IAudioEndpointVolume is None or CLSCTX_ALL is None:
			self._warn_volume_once("Ses kontrolu icin pycaw ve comtypes paketlerini kurun: pip install pycaw comtypes")
			return
		if self.last_volume is not None and abs(self.last_volume - percent) < 2:
			return
		try:
			endpoint = self._ensure_volume_endpoint()
			if endpoint is None:
				self._warn_volume_once("Ses aygitina erisilemedi.")
				return
			scalar = float(np.clip(percent, 0, 100) / 100)
			endpoint.SetMasterVolumeLevelScalar(scalar, None)
			self.last_volume = percent
		except Exception as exc:  # pragma: no cover - hardware dependent
			self._warn_volume_once(f"Ses guncellenemedi: {exc}")

	def _apply_brightness(self, percent: int) -> None:
		if sbc is None:
			self._warn_brightness_once(
				"Parlaklik kontrolu icin screen_brightness_control paketini kurun: pip install screen_brightness_control",
			)
			return
		if self.last_brightness is not None and abs(self.last_brightness - percent) < 2:
			return
		try:
			sbc.set_brightness(int(np.clip(percent, 0, 100)), no_return=True)
			self.last_brightness = percent
		except Exception as exc:  # pragma: no cover - hardware dependent
			self._warn_brightness_once(f"Parlaklik guncellenemedi: {exc}")

	def _warn_volume_once(self, message: str) -> None:
		if not self._warned_volume:
			print(message)
			self._warned_volume = True

	def _warn_brightness_once(self, message: str) -> None:
		if not self._warned_brightness:
			print(message)
			self._warned_brightness = True

	def media_next(self) -> bool:
		return self._send_media_key(0xB0, "Sonraki sarki")

	def media_previous(self) -> bool:
		return self._send_media_key(0xB1, "Onceki sarki")

	def media_play_pause(self) -> bool:
		"""Toggle play/pause media key."""
		return self._send_media_key(0xB3, "Oynatma/Durdurma")

	def _send_media_key(self, vk_code: int, action: str) -> bool:
		try:
			user32 = ctypes.windll.user32  # type: ignore[attr-defined]
		except Exception as exc:
			self._warn_media_once(f"{action} komutu gonderilemedi: {exc}")
			return False
		KEYEVENTF_KEYUP = 0x0002
		try:
			user32.keybd_event(vk_code, 0, 0, 0)
			user32.keybd_event(vk_code, 0, KEYEVENTF_KEYUP, 0)
			self._warned_media = False
			return True
		except Exception as exc:
			self._warn_media_once(f"{action} komutu gonderilemedi: {exc}")
			return False

	def _warn_media_once(self, message: str) -> None:
		if not self._warned_media:
			print(message)
			self._warned_media = True

	def _ensure_volume_endpoint(self, refresh: bool = False):
		if self._volume_endpoint is not None and not refresh:
			return self._volume_endpoint
		if AudioUtilities is None or IAudioEndpointVolume is None or CLSCTX_ALL is None:
			return None
		if not self._com_initialized and CoInitialize is not None:
			try:
				CoInitialize()
				self._com_initialized = True
			except Exception as exc:  # pragma: no cover - hardware dependent
				self._warn_volume_once(f"COM baslatilamadi: {exc}")
		device = AudioUtilities.GetSpeakers()
		if hasattr(device, "EndpointVolume") and device.EndpointVolume is not None:
			self._volume_endpoint = cast(device.EndpointVolume, POINTER(IAudioEndpointVolume))
		else:
			interface = device.Activate(IAudioEndpointVolume._iid_, CLSCTX_ALL, None)
			self._volume_endpoint = cast(interface, POINTER(IAudioEndpointVolume))
		return self._volume_endpoint

	def _cleanup_com(self) -> None:
		if self._com_initialized and CoUninitialize is not None:
			try:
				CoUninitialize()
			except Exception:
				pass


def main() -> None:
	meter = ThumbIndexMeter()
	controller = SystemController()
	face_detection = mp.solutions.face_detection.FaceDetection(model_selection=0, min_detection_confidence=0.6)
	cap = cv2.VideoCapture(0, cv2.CAP_DSHOW)

	if not cap.isOpened():
		raise RuntimeError("Kamera acilamadi. Baglantiyi kontrol edin.")

	# Ensure OpenCV UI window is created immediately when engine starts.
	cv2.namedWindow("Bas-Parmak / Isaret Parmagi", cv2.WINDOW_NORMAL)
	cv2.resizeWindow("Bas-Parmak / Isaret Parmagi", 1280, 720)

	print(
		"Komutlar:\n"
		"  Z: Simdiki mesafeyi 0% (kapali) olarak kaydet\n"
		"  X: Simdiki mesafeyi 100% (acik) olarak kaydet\n"
		"  1: Ses kontrolunu ac/kapa (Sol el)\n"
		"  2: Parlaklik kontrolunu ac/kapa (Sag el)\n"
		"  Q: Cikis\n"
		"  Sol el icin 2 hizli cimdik: Ses kontrolunu 3 sn aktiflestir\n"
		"  Sag el icin 2 hizli cimdik: Parlaklik kontrolunu 3 sn aktiflestir\n"
		"  Iki elle bas parmak yukari (thumbs up): Sanal klavyeyi ac/kapat\n"
		"  Iki el acik (5 parmak) yan yana: Ekran goruntusu al\n"
		"  Iki el acik (5 parmak): Medya oynat/durdur\n"
		"  Iki el isaret parmagi 90 derece aciyla temas + 1 sn: Uygulamadan cik\n"
		"  Kullanici kameradan cikarsa ekran otomatik kilitlenir\n"
		"  Eller birlesip yavas ayrilirsa: Medya durdur/devam ettir\n"
		"\nSag el -> Parlaklik | Sol el -> Ses"
	)

	control_server: ThreadingHTTPServer | None = None
	try:
		control_server = start_control_server(control_bridge, CONTROL_SERVER_HOST, CONTROL_SERVER_PORT)
		print(
			f"Kontrol API baslatildi: http://{CONTROL_SERVER_HOST}:{CONTROL_SERVER_PORT}/status"
		)
	except OSError as exc:
		print(f"Kontrol API baslatilamadi: {exc}")
		control_server = None

	control_bridge.update_status(
		volume_enabled=controller.enable_volume,
		brightness_enabled=controller.enable_brightness,
		media_next_enabled=controller.enable_media_next,
		media_previous_enabled=controller.enable_media_previous,
		volume_active=False,
		brightness_active=False,
		media_next_active=False,
		media_previous_active=False,
		presence_detected=False,
		swipe_blocked=False,
		last_screenshot="",
		message="",
	)

	screenshot_open_threshold = 80
	screenshot_release_threshold = 65
	screenshot_hold_required = 0.35
	screenshot_ready = True
	screenshot_hold_start = 0.0
	screenshot_message_until = 0.0
	screenshot_message_text = ""
	volume_active_until = 0.0
	brightness_active_until = 0.0
	media_next_active_until = 0.0
	media_previous_active_until = 0.0
	control_feedback_text = ""
	control_feedback_until = 0.0
	double_pinch_window = 1.0
	control_active_duration = 3.0
	pinch_contact_ratio = 0.24
	pinch_release_ratio = 0.34
	control_pinch_states = {
		"Left": {
			"is_pinching": False,
			"count": 0,
			"window_start": 0.0,
			"await_release": False,
		},
		"Right": {
			"is_pinching": False,
			"count": 0,
			"window_start": 0.0,
			"await_release": False,
		},
	}
	swipe_states = {
		"Left": {
			"active": False,
			"direction": "",
			"start_x": 0.0,
			"start_time": 0.0,
			"cooldown_until": 0.0,
		},
		"Right": {
			"active": False,
			"direction": "",
			"start_x": 0.0,
			"start_time": 0.0,
			"cooldown_until": 0.0,
		},
	}
	swipe_start_ratio = 0.26
	swipe_min_distance_ratio = 0.48
	swipe_max_duration = 1.1
	swipe_min_speed = 320.0
	swipe_cooldown = 1.2
	swipe_feedback_text = ""
	swipe_feedback_until = 0.0
	presence_lock_delay = 15.0
	lock_cooldown_duration = 25.0
	last_presence_time = time.monotonic()
	lock_cooldown_until = 0.0
	presence_status_text = "Kullanici algilandi"
	keyboard_gesture = {
		"holding": False,
		"start_distance": 0.0,
		"start_time": 0.0,
		"start_cross": 0.0,
		"cooldown_until": 0.0,
	}
	keyboard_message_text = ""
	keyboard_message_until = 0.0
	keyboard_hold_ratio = 0.06
	keyboard_release_ratio = 0.2
	keyboard_min_delta_ratio = 0.1
	keyboard_min_hold_time = 0.18
	keyboard_max_hold_time = 2.2
	keyboard_cooldown_duration = 6.0
	keyboard_swipe_preblock = 0.6
	keyboard_touch_ratio = 0.045
	keyboard_block_swipe_until = 0.0
	# Index-touch-to-quit gesture state
	index_touch = {
		"holding": False,
		"start_time": 0.0,
	}
	index_touch_required = 1.0  # seconds
	index_touch_angle_dot_abs_threshold = 0.35
	index_touch_vertical_ratio = 0.55
	index_touch_distance_ratio = 0.03
	last_screenshot_filename = ""
	screenshot_request_pending = False
	quit_requested = False
	# Both-hands-open (five) -> toggle play/pause
	play_toggle_cooldown = 1.0
	play_toggle_cooldown_until = 0.0

	try:
		while True:
			success, frame = cap.read()
			if not success:
				print("Kare alinmadi, kamera baglantisini kontrol edin.")
				break

			frame = cv2.flip(frame, 1)
			processed_frame, hands = meter.process(frame)
			current_time = time.monotonic()
			for action, payload in control_bridge.fetch_actions():
				if action == "toggle_volume":
					controller.toggle_volume()
					if not controller.enable_volume:
						volume_active_until = 0.0
				elif action == "toggle_brightness":
					controller.toggle_brightness()
					if not controller.enable_brightness:
						brightness_active_until = 0.0
				elif action == "set_volume_control":
					controller.set_volume_enabled(bool(payload))
					if not controller.enable_volume:
						volume_active_until = 0.0
				elif action == "set_brightness_control":
					controller.set_brightness_enabled(bool(payload))
					if not controller.enable_brightness:
						brightness_active_until = 0.0
				elif action == "set_media_next_control":
					controller.set_media_next_enabled(bool(payload))
				elif action == "set_media_previous_control":
					controller.set_media_previous_enabled(bool(payload))
				elif action == "set_screenshot_control":
					controller.set_screenshot_enabled(bool(payload))
				elif action == "request_screenshot":
					screenshot_request_pending = True
			frame_h, frame_w = processed_frame.shape[:2]
			frame_diag = math.hypot(frame_w, frame_h)
			has_face = False
			face_results = None
			try:
				face_results = face_detection.process(cv2.cvtColor(processed_frame, cv2.COLOR_BGR2RGB))
				has_face = bool(face_results.detections)
			except Exception:
				has_face = False
			presence_detected = bool(hands) or has_face
			if presence_detected:
				last_presence_time = current_time
				presence_status_text = "Kullanici algilandi"
			else:
				absence_duration = current_time - last_presence_time
				if absence_duration >= presence_lock_delay:
					presence_status_text = "Kullanici yok - kilitlenecek"
				else:
					presence_status_text = f"Kullanici yok: {absence_duration:.1f} sn"
				if (
					absence_duration >= presence_lock_delay
					and current_time >= lock_cooldown_until
				):
					if lock_screen():
						print("Kullanici ayrildi - ekran kilitlendi.")
						presence_status_text = "Kullanici yok - ekran kilitlendi"
					else:
						print("Kullanici ayrildi ancak ekran kilitlenemedi.")
					lock_cooldown_until = current_time + lock_cooldown_duration

			two_hands = False
			left_center = right_center = None
			left_thumb = right_thumb = None
			left_index = right_index = None
			hands_distance = None
			min_cross_distance = None
			if hands:
				two_hands = "Left" in hands and "Right" in hands
				if two_hands:
					left_data = hands["Left"]
					right_data = hands["Right"]
					left_center = np.array(left_data["center"], dtype=float)
					right_center = np.array(right_data["center"], dtype=float)
					hands_distance = float(np.linalg.norm(left_center - right_center))
					left_thumb = np.array(left_data["thumb"], dtype=float)
					right_thumb = np.array(right_data["thumb"], dtype=float)
					left_index = np.array(left_data["index"], dtype=float)
					right_index = np.array(right_data["index"], dtype=float)
					left_points = [left_thumb, left_index, left_center]
					right_points = [right_thumb, right_index, right_center]
					min_cross_distance = min(
						float(np.linalg.norm(lp - rp)) for lp in left_points for rp in right_points
					)
			user_center_ratio = None
			if face_results and getattr(face_results, "detections", None):
				detection = face_results.detections[0]
				location = detection.location_data if detection.location_data else None
				if location:
					bbox = location.relative_bounding_box
					if bbox:
						user_center_ratio = float(bbox.xmin + bbox.width * 0.5)
			if user_center_ratio is None:
				if two_hands and left_center is not None and right_center is not None:
					user_center_ratio = float(((left_center[0] + right_center[0]) * 0.5) / max(frame_w, 1))
				elif "Left" in hands:
					user_center_ratio = float(hands["Left"]["center"][0] / max(frame_w, 1))
				elif "Right" in hands:
					user_center_ratio = float(hands["Right"]["center"][0] / max(frame_w, 1))
			if user_center_ratio is not None:
				user_center_ratio = float(np.clip(user_center_ratio, 0.0, 1.0))

			keyboard_holding_display = keyboard_gesture["holding"]
			keyboard_cooldown_remaining = max(0.0, keyboard_gesture["cooldown_until"] - current_time)
			touch_threshold = max(35.0, frame_diag * keyboard_touch_ratio)
			if two_hands and hands_distance is not None:
				if current_time >= keyboard_gesture["cooldown_until"]:
					start_threshold = max(45.0, frame_diag * keyboard_hold_ratio)
					min_delta = max(55.0, frame_diag * keyboard_min_delta_ratio)
					if not keyboard_gesture["holding"]:
						if hands_distance <= start_threshold or (
							min_cross_distance is not None and min_cross_distance <= touch_threshold
						):
							keyboard_gesture["holding"] = True
							keyboard_gesture["start_distance"] = hands_distance
							keyboard_gesture["start_time"] = current_time
							keyboard_gesture["start_cross"] = float(min_cross_distance or 0.0)
							keyboard_block_swipe_until = max(keyboard_block_swipe_until, current_time + keyboard_swipe_preblock)
					else:
						elapsed = current_time - keyboard_gesture["start_time"]
						release_threshold = max(
							keyboard_gesture["start_distance"] + max(40.0, min_delta * 0.6),
							frame_diag * keyboard_release_ratio,
						)
						distance_delta = hands_distance - keyboard_gesture["start_distance"]
						cross_clear = (
							min_cross_distance is None
							or keyboard_gesture["start_cross"] <= 0.0
							or min_cross_distance >= touch_threshold * 1.35
						)
						if (
							distance_delta >= min_delta
							and hands_distance >= release_threshold
							and elapsed >= keyboard_min_hold_time
							and cross_clear
						):
							keyboard_gesture["holding"] = False
							keyboard_gesture["start_time"] = 0.0
							keyboard_gesture["start_distance"] = 0.0
							keyboard_gesture["start_cross"] = 0.0
							keyboard_gesture["cooldown_until"] = current_time + keyboard_cooldown_duration
							success = controller.media_play_pause()
							if success:
								keyboard_message_text = "Medya durdur/devam ettir"
							else:
								keyboard_message_text = "Medya komutu gonderilemedi"
							keyboard_message_until = current_time + 2.0
						elif elapsed > keyboard_max_hold_time or distance_delta < -40.0:
							keyboard_gesture["holding"] = False
							keyboard_gesture["start_time"] = 0.0
							keyboard_gesture["start_distance"] = 0.0
							keyboard_gesture["start_cross"] = 0.0
			else:
				keyboard_gesture["holding"] = False
				keyboard_gesture["start_time"] = 0.0
				keyboard_gesture["start_distance"] = 0.0
				keyboard_gesture["start_cross"] = 0.0

			keyboard_holding_display = keyboard_gesture["holding"]
			if current_time < keyboard_gesture["cooldown_until"]:
				keyboard_cooldown_remaining = keyboard_gesture["cooldown_until"] - current_time
			else:
				keyboard_cooldown_remaining = 0.0

			percents: Dict[str, int] = {}
			hand_labels = {
				"Left": "Sol El (Ses)",
				"Right": "Sag El (Parlaklik)",
			}
			if hands:
				for label, data in hands.items():
					percent = meter.map_to_percent(data["distance"])
					percents[label] = percent
					text = f"{hand_labels.get(label, label)}: {percent}%"
					text_origin = (int(data["center"][0]) - 90, int(data["center"][1]) - 30)
					text_origin = (max(text_origin[0], 10), max(text_origin[1], 30))
					if label == "Left":
						active_until = volume_active_until
						active_color = (255, 215, 0)
					else:
						active_until = brightness_active_until
						active_color = (0, 255, 0)
					if current_time < active_until:
						color = active_color
					else:
						color = (120, 120, 120)
					cv2.putText(
						processed_frame,
						text,
						text_origin,
						cv2.FONT_HERSHEY_SIMPLEX,
						0.6,
						color,
						2,
						cv2.LINE_AA,
					)
					cv2.putText(
						processed_frame,
						f"Mesafe: {data['distance']:.1f} px",
						(text_origin[0], text_origin[1] + 25),
						cv2.FONT_HERSHEY_SIMPLEX,
						0.5,
						(200, 200, 200),
						1,
						cv2.LINE_AA,
					)
					normalized_distance = float(data.get("normalized_distance", 1.0))
					touching = normalized_distance <= pinch_contact_ratio
					touch_text = "Temas: EVET" if touching else "Temas: HAYIR"
					touch_color = (0, 220, 180) if touching else (160, 180, 200)
					cv2.putText(
						processed_frame,
						touch_text,
						(text_origin[0], text_origin[1] + 45),
						cv2.FONT_HERSHEY_SIMPLEX,
						0.5,
						touch_color,
						1,
						cv2.LINE_AA,
					)
			else:
				cv2.putText(
					processed_frame,
					"Eller algilanmadi",
					(40, 120),
					cv2.FONT_HERSHEY_SIMPLEX,
					0.7,
					(0, 0, 255),
					2,
					cv2.LINE_AA,
				)

			left_percent = percents.get("Left")
			right_percent = percents.get("Right")
			swipe_start_boundary = frame_w * swipe_start_ratio
			swipe_end_boundary = frame_w * (1.0 - swipe_start_ratio)
			swipe_min_distance = max(frame_w * swipe_min_distance_ratio, 200.0)
			for label in ("Left", "Right"):
				swipe_state = swipe_states[label]
				pinch_state = control_pinch_states[label]
				percent = percents.get(label)
				data = hands.get(label)
				if percent is None or data is None:
					swipe_state["active"] = False
					swipe_state["direction"] = ""
					swipe_state["start_x"] = 0.0
					swipe_state["start_time"] = 0.0
					pinch_state["is_pinching"] = False
					pinch_state["count"] = 0
					pinch_state["window_start"] = 0.0
					pinch_state["await_release"] = False
					continue

				normalized_distance = float(data.get("normalized_distance", 1.0))
				is_touching = normalized_distance <= pinch_contact_ratio
				should_release = normalized_distance >= pinch_release_ratio

				if is_touching:
					if pinch_state.get("await_release", False):
						pass
					elif not pinch_state["is_pinching"]:
						now = current_time
						if pinch_state["window_start"] == 0.0 or (now - pinch_state["window_start"]) > double_pinch_window:
							pinch_state["count"] = 0
							pinch_state["window_start"] = now
						pinch_state["is_pinching"] = True
						pinch_state["count"] += 1
						if pinch_state["count"] >= 2:
							action_msg = ""
							if label == "Left":
								if controller.enable_volume:
									volume_active_until = now + control_active_duration
									action_msg = "Ses kontrolu 3 sn aktif"
									print(action_msg)
								else:
									action_msg = "Ses kontrolu devre disi (Panelden aktif edin)"
							else:
								if controller.enable_brightness:
									brightness_active_until = now + control_active_duration
									action_msg = "Parlaklik kontrolu 3 sn aktif"
									print(action_msg)
								else:
									action_msg = "Parlaklik kontrolu devre disi (Panelden aktif edin)"
							control_feedback_text = action_msg
							control_feedback_until = now + 2.0
							pinch_state["count"] = 0
							pinch_state["window_start"] = 0.0
							pinch_state["is_pinching"] = False
							pinch_state["await_release"] = True
					elif should_release:
						if pinch_state["is_pinching"] or pinch_state.get("await_release", False):
							pinch_state["is_pinching"] = False
							pinch_state["await_release"] = False
						if (
							pinch_state["window_start"] > 0.0
							and (current_time - pinch_state["window_start"]) > double_pinch_window
						):
							pinch_state["count"] = 0
							pinch_state["window_start"] = 0.0
				else:
					if (
						pinch_state["window_start"] > 0.0
						and (current_time - pinch_state["window_start"]) > double_pinch_window
					):
						pinch_state["count"] = 0
						pinch_state["window_start"] = 0.0
					pinch_state["is_pinching"] = False

				if keyboard_gesture["holding"] or current_time < keyboard_block_swipe_until:
					swipe_state["active"] = False
					swipe_state["direction"] = ""
					continue

				state_cooldown = swipe_state.get("cooldown_until", 0.0)
				if current_time < state_cooldown:
					swipe_state["active"] = False
					continue

				center_x = float(data["center"][0])
				now = current_time
				if not swipe_state["active"]:
					if center_x <= swipe_start_boundary:
						swipe_state["active"] = True
						swipe_state["direction"] = "lr"
						swipe_state["start_x"] = center_x
						swipe_state["start_time"] = now
					elif center_x >= swipe_end_boundary:
						swipe_state["active"] = True
						swipe_state["direction"] = "rl"
						swipe_state["start_x"] = center_x
						swipe_state["start_time"] = now
					continue

				duration = now - swipe_state["start_time"]
				if duration > swipe_max_duration:
					swipe_state["active"] = False
					continue

				distance_px = center_x - swipe_state["start_x"]
				if swipe_state["direction"] == "lr" and distance_px <= 0:
					swipe_state["active"] = False
					continue
				if swipe_state["direction"] == "rl" and distance_px >= 0:
					swipe_state["active"] = False
					continue
				distance_abs = abs(distance_px)
				speed_px = distance_abs / max(duration, 1e-3)

				success = False
				action_text = ""
				disabled_message = ""
				triggered = False
				if swipe_state["direction"] == "lr" and center_x >= swipe_end_boundary:
					if distance_abs >= swipe_min_distance and speed_px >= swipe_min_speed:
						triggered = True
						if controller.enable_media_next:
							success = controller.media_next()
							action_text = "Medya: Sonraki sarki"
							if success:
								media_next_active_until = current_time + 1.2
						else:
							disabled_message = "Medya ileri algilama kapali"
				elif swipe_state["direction"] == "rl" and center_x <= swipe_start_boundary:
					if distance_abs >= swipe_min_distance and speed_px >= swipe_min_speed:
						triggered = True
						if controller.enable_media_previous:
							success = controller.media_previous()
							action_text = "Medya: Onceki sarki"
							if success:
								media_previous_active_until = current_time + 1.2
						else:
							disabled_message = "Medya geri algilama kapali"

				if triggered:
					if disabled_message:
						swipe_feedback_text = disabled_message
						feedback_duration = 1.5
					elif success:
						print(action_text)
						swipe_feedback_text = action_text
						feedback_duration = 2.0
					else:
						swipe_feedback_text = "Medya komutu gonderilemedi"
						feedback_duration = 2.0
					swipe_feedback_until = current_time + feedback_duration
					swipe_state["cooldown_until"] = now + swipe_cooldown
					swipe_state["active"] = False
				else:
					if swipe_state["direction"] == "lr" and center_x >= swipe_end_boundary:
						swipe_state["cooldown_until"] = now + 0.3
						swipe_state["active"] = False
					elif swipe_state["direction"] == "rl" and center_x <= swipe_start_boundary:
						swipe_state["cooldown_until"] = now + 0.3
						swipe_state["active"] = False

			left_percent = percents.get("Left")
			right_percent = percents.get("Right")

			if screenshot_request_pending:
				screenshot_path = capture_screenshot()
				last_screenshot_filename = screenshot_path.name
				screenshot_message_text = f"Ekran goruntusu kaydedildi: {last_screenshot_filename}"
				screenshot_message_until = current_time + 2.5
				print(screenshot_message_text)
				screenshot_request_pending = False
				control_bridge.update_status(last_screenshot=last_screenshot_filename)

			# Screenshot: both hands fully open (all 5 fingers) and side by side
			both_hands_all_open = False
			if two_hands and left_center is not None and right_center is not None:
				left_lm_ss = hands["Left"]["landmarks"]
				right_lm_ss = hands["Right"]["landmarks"]
				left_open = are_all_fingers_open(left_lm_ss)
				right_open = are_all_fingers_open(right_lm_ss)
				vertical_dist = abs(float(left_center[1]) - float(right_center[1]))
				side_by_side = vertical_dist < frame_h * 0.25
				both_hands_all_open = left_open and right_open and side_by_side

			hold_duration = 0.0
			if both_hands_all_open:
				if screenshot_hold_start <= 0.0:
					screenshot_hold_start = current_time
				hold_duration = current_time - screenshot_hold_start
			else:
				screenshot_hold_start = 0.0
				screenshot_ready = True
			if both_hands_all_open and screenshot_ready and hold_duration >= screenshot_hold_required:
				screenshot_path = capture_screenshot()
				screenshot_ready = False
				last_screenshot_filename = screenshot_path.name
				screenshot_message_text = f"Ekran goruntusu kaydedildi: {last_screenshot_filename}"
				screenshot_message_until = current_time + 2.5
				print(screenshot_message_text)
				control_bridge.update_status(last_screenshot=last_screenshot_filename)
			if current_time >= screenshot_message_until:
				screenshot_message_text = ""

			# --- Both-hands-open: toggle media play/pause when both hands show five fingers ---
			both_hands_all_open_simple = False
			if two_hands and left_center is not None and right_center is not None:
				left_lm_play = hands["Left"]["landmarks"]
				right_lm_play = hands["Right"]["landmarks"]
				left_open_play = are_all_fingers_open(left_lm_play)
				right_open_play = are_all_fingers_open(right_lm_play)
				both_hands_all_open_simple = left_open_play and right_open_play

			if both_hands_all_open_simple and current_time >= play_toggle_cooldown_until:
				try:
					success = controller.media_play_pause()
					if success:
						print("Medya: oynatma/durdurma toggled")
					play_toggle_cooldown_until = current_time + play_toggle_cooldown
				except Exception:
					pass

			# --- Index-finger touch to quit: index tips touch with ~90-degree angle for 1 second ---
			if two_hands and left_index is not None and right_index is not None:
				index_touch_threshold = max(28.0, frame_diag * index_touch_distance_ratio)
				index_tip_dist = float(np.linalg.norm(left_index - right_index))
				left_lm = hands["Left"]["landmarks"]
				right_lm = hands["Right"]["landmarks"]
				left_mcp = np.array(left_lm[5], dtype=float)
				right_mcp = np.array(right_lm[5], dtype=float)
				v_left = left_index - left_mcp
				v_right = right_index - right_mcp
				ln = float(np.linalg.norm(v_left)) + 1e-6
				rn = float(np.linalg.norm(v_right)) + 1e-6
				left_unit = v_left / ln
				right_unit = v_right / rn
				angle_dot = float(np.dot(left_unit, right_unit))
				left_vertical = abs(float(left_unit[1])) >= index_touch_vertical_ratio
				right_vertical = abs(float(right_unit[1])) >= index_touch_vertical_ratio
				is_perpendicular = abs(angle_dot) <= index_touch_angle_dot_abs_threshold

				if index_tip_dist <= index_touch_threshold and left_vertical and right_vertical and is_perpendicular:
					if not index_touch["holding"]:
						index_touch["holding"] = True
						index_touch["start_time"] = current_time
					else:
						hold_time = current_time - index_touch["start_time"]
						if hold_time >= index_touch_required:
							print("90 derece index-touch quit gesture detected - exiting.")
							quit_requested = True
				else:
					index_touch["holding"] = False
					index_touch["start_time"] = 0.0

			if quit_requested:
				raise SystemExit("Index-touch quit gesture triggered")

			volume_active = controller.enable_volume and current_time < volume_active_until
			brightness_active = controller.enable_brightness and current_time < brightness_active_until
			media_next_active = current_time < media_next_active_until
			media_previous_active = current_time < media_previous_active_until
			control_active = volume_active or brightness_active
			control_percents: Dict[str, int] = {}
			if volume_active and left_percent is not None:
				control_percents["Left"] = left_percent
			if brightness_active and right_percent is not None:
				control_percents["Right"] = right_percent
			controller.update(control_percents, active=control_active)

			if meter.zero_distance and meter.full_distance:
				cv2.putText(
					processed_frame,
					f"Kalibrasyon: 0%={meter.zero_distance:.1f}px | 100%={meter.full_distance:.1f}px",
					(40, 170),
					cv2.FONT_HERSHEY_SIMPLEX,
					0.5,
					(180, 220, 255),
					1,
					cv2.LINE_AA,
				)

			status_text = controller.status_text()
			cv2.putText(
				processed_frame,
				status_text,
				(40, 210),
				cv2.FONT_HERSHEY_SIMPLEX,
				0.6,
				(180, 220, 255),
				2,
				cv2.LINE_AA,
			)

			volume_remaining = max(0.0, volume_active_until - current_time) if volume_active else 0.0
			brightness_remaining = (
				max(0.0, brightness_active_until - current_time) if brightness_active else 0.0
			)

			overlay_lines: list[tuple[str, tuple[int, int, int]]] = []
			if control_feedback_text and current_time < control_feedback_until:
				overlay_lines.append((control_feedback_text, (0, 200, 255)))
			elif control_feedback_text and current_time >= control_feedback_until:
				control_feedback_text = ""
			if keyboard_holding_display:
				overlay_lines.append(("Medya durdur/devam: elleri yavasca ayirin", (0, 200, 255)))
			elif keyboard_cooldown_remaining > 0.0:
				overlay_lines.append((f"Jest beklemede: {keyboard_cooldown_remaining:.1f} sn", (150, 150, 150)))
			if not overlay_lines:
				if volume_active:
					overlay_lines.append((f"Ses kontrolu {volume_remaining:.1f} sn aktif", (0, 200, 255)))
				if brightness_active:
					overlay_lines.append(
						(f"Parlaklik kontrolu {brightness_remaining:.1f} sn aktif", (0, 255, 200))
					)
				if not overlay_lines:
					overlay_lines.append(
						("Kontrol pasif - Sol/Sag el icin 2 kez cimdik yapin", (0, 128, 255))
					)
			for idx, (line_text, color) in enumerate(overlay_lines):
				cv2.putText(
					processed_frame,
					line_text,
					(40, 245 + idx * 28),
					cv2.FONT_HERSHEY_SIMPLEX,
					0.6,
					color,
					2,
					cv2.LINE_AA,
				)
			if presence_detected:
				presence_color = (120, 220, 120)
			else:
				presence_color = (0, 165, 255)
			cv2.putText(
				processed_frame,
				presence_status_text,
				(40, 340),
				cv2.FONT_HERSHEY_SIMPLEX,
				0.55,
				presence_color,
				2,
				cv2.LINE_AA,
			)
			if screenshot_message_text:
				if current_time < screenshot_message_until:
					cv2.putText(
						processed_frame,
						screenshot_message_text,
						(40, 280),
						cv2.FONT_HERSHEY_SIMPLEX,
						0.55,
						(255, 200, 0),
						2,
						cv2.LINE_AA,
					)
				else:
					screenshot_message_text = ""
			if keyboard_message_text:
				if current_time < keyboard_message_until:
					cv2.putText(
						processed_frame,
						keyboard_message_text,
						(40, 305),
						cv2.FONT_HERSHEY_SIMPLEX,
						0.55,
						(200, 210, 255),
						2,
						cv2.LINE_AA,
					)
				else:
					keyboard_message_text = ""
			if swipe_feedback_text:
				if current_time < swipe_feedback_until:
					cv2.putText(
						processed_frame,
						swipe_feedback_text,
						(40, 330),
						cv2.FONT_HERSHEY_SIMPLEX,
						0.55,
						(255, 160, 120),
						2,
						cv2.LINE_AA,
					)
				else:
					swipe_feedback_text = ""

			control_bridge.update_status(
				volume_enabled=controller.enable_volume,
				brightness_enabled=controller.enable_brightness,
				media_next_enabled=controller.enable_media_next,
				media_previous_enabled=controller.enable_media_previous,
				volume_active=volume_active,
				brightness_active=brightness_active,
				media_next_active=media_next_active,
				media_previous_active=media_previous_active,
				presence_detected=presence_detected,
				last_screenshot=last_screenshot_filename,
				swipe_blocked=current_time < keyboard_block_swipe_until,
				message=(
					control_feedback_text
					or screenshot_message_text
					or keyboard_message_text
					or swipe_feedback_text
					or presence_status_text
				),
			)

			cv2.imshow("Bas-Parmak / Isaret Parmagi", processed_frame)

			has_hand_distance = bool(hands)
			key = cv2.waitKey(1) & 0xFF
			if key in (ord("q"), ord("Q")):
				raise SystemExit("Quit requested (keyboard)")
			if key in (ord("z"), ord("Z")) and has_hand_distance:
				distance_value = next(iter(hands.values()))["distance"]
				meter.zero_distance = distance_value
				print(f"0% mesafesi guncellendi: {distance_value:.2f} px")
			if key in (ord("x"), ord("X")) and has_hand_distance:
				distance_value = next(iter(hands.values()))["distance"]
				meter.full_distance = distance_value
				print(f"100% mesafesi guncellendi: {distance_value:.2f} px")
			if key in (ord("1"), ord("!")):
				controller.toggle_volume()
			if key in (ord("2"), ord("@")):
				controller.toggle_brightness()
	except KeyboardInterrupt:
		print("Klavye kesmesi alindi, motor temiz kapatiliyor.")
	finally:
		if control_server is not None:
			try:
				control_server.shutdown()
			except Exception:
				pass
			try:
				control_server.server_close()
			except Exception:
				pass
		face_detection.close()
		cap.release()
		cv2.destroyAllWindows()


if __name__ == "__main__":
	main()
