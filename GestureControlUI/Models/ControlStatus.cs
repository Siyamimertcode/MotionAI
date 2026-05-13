using System.Text.Json.Serialization;

namespace GestureControlUI;

internal sealed class ControlStatus
{
	[JsonPropertyName("volume_enabled")]
	public bool VolumeEnabled { get; set; }

	[JsonPropertyName("brightness_enabled")]
	public bool BrightnessEnabled { get; set; }

	[JsonPropertyName("media_next_enabled")]
	public bool MediaNextEnabled { get; set; }

	[JsonPropertyName("media_previous_enabled")]
	public bool MediaPreviousEnabled { get; set; }

	[JsonPropertyName("screenshot_enabled")]
	public bool ScreenshotEnabled { get; set; }

	[JsonPropertyName("split_enabled")]
	public bool SplitEnabled { get; set; }

	[JsonPropertyName("volume_active")]
	public bool VolumeActive { get; set; }

	[JsonPropertyName("brightness_active")]
	public bool BrightnessActive { get; set; }

	[JsonPropertyName("media_next_active")]
	public bool MediaNextActive { get; set; }

	[JsonPropertyName("media_previous_active")]
	public bool MediaPreviousActive { get; set; }

	[JsonPropertyName("presence_detected")]
	public bool PresenceDetected { get; set; }

	[JsonPropertyName("split_active")]
	public bool SplitActive { get; set; }

	[JsonPropertyName("split_bias")]
	public string SplitBias { get; set; } = "even";

	[JsonPropertyName("last_screenshot")]
	public string LastScreenshot { get; set; } = string.Empty;

	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;
}