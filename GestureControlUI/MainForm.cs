using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace GestureControlUI;

public partial class MainForm : Form
{
	private static readonly Icon? AppIcon = LoadAppIcon();
	private ControlApiClient? _apiClient;
	private Process? _engineProcess;
	private AppSettings _settings = new();
	private bool _isRefreshing;
	private bool _suppressToggleEvents;
	private bool _suppressLockEvents;
	private readonly object _statusLock = new();
	private string _lastEngineOutput = string.Empty;
	private const string VolumeToggleLabel = "Sol eli algıla";
	private const string BrightnessToggleLabel = "Sağ eli algıla";
	private const string MediaNextToggleLabel = "Medya ileri algıla";
	private const string MediaPreviousToggleLabel = "Medya geri algıla";
	private const string ScreenshotToggleLabel = "Ekran görüntüsü algıla";
	private const string SplitToggleLabel = "Pencere bölme algıla";
	
	// Modern Professional Color Palette
	private static readonly Color DarkBackground = Color.FromArgb(11, 13, 23);      // Deep navy
	private static readonly Color CardBackground = Color.FromArgb(18, 22, 40);      // Lighter navy
	private static readonly Color CardBorder = Color.FromArgb(45, 60, 120);         // Blue accent
	private static readonly Color TextPrimary = Color.FromArgb(245, 245, 250);      // Near white
	private static readonly Color TextSecondary = Color.FromArgb(180, 190, 220);    // Soft blue-white
	private static readonly Color AccentCyan = Color.FromArgb(100, 220, 255);       // Soft cyan
	private static readonly Color AccentPurple = Color.FromArgb(150, 100, 255);     // Soft purple
	private static readonly Color SurfaceBackground = DarkBackground;
	private static readonly Color AccentNeutral = Color.FromArgb(80, 95, 145);

	public MainForm()
	{
		InitializeComponent();
		DoubleBuffered = true;
		if (AppIcon != null)
		{
			Icon = AppIcon;
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool DestroyIcon(IntPtr hIcon);

	private static Icon? LoadAppIcon()
	{
		try
		{
			var iconPath = Path.Combine(AppContext.BaseDirectory, "assets", "motionai.png");
			if (!File.Exists(iconPath))
			{
				return null;
			}

			using var src = (Bitmap)Image.FromFile(iconPath);
			using var bmp = new Bitmap(src, new Size(32, 32));
			var hIcon = bmp.GetHicon();
			try
			{
				return (Icon)Icon.FromHandle(hIcon).Clone();
			}
			finally
			{
				DestroyIcon(hIcon);
			}
		}
		catch
		{
			return null;
		}
	}

	private static void AppendDebugLog(string message)
	{
		try
		{
			string logPath = Path.Combine(AppContext.BaseDirectory, "debug.txt");
			File.AppendAllText(logPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
		}
		catch
		{
			// ignore log failures
		}
	}

	private void MainForm_Load(object? sender, EventArgs e)
	{
		ApplyTheme();
		_settings = LoadSettings();
		pythonPathTextBox.Text = _settings.PythonPath;
		scriptPathTextBox.Text = _settings.ScriptPath;
		workingDirTextBox.Text = _settings.WorkingDirectory;
		_suppressLockEvents = true;
		lockMinutesUpDown.Value = ClampToControlRange(lockMinutesUpDown, _settings.LockMinutes);
		lockSecondsUpDown.Value = ClampToControlRange(lockSecondsUpDown, _settings.LockSeconds);
		_suppressLockEvents = false;
		EnsureWorkingDirectoryDefaults();
		splitBiasComboBox.SelectedIndex = 0;

		try
		{
			var baseUri = new Uri(_settings.ApiBaseUrl ?? "http://127.0.0.1:8765", UriKind.Absolute);
			_apiClient = new ControlApiClient(baseUri);
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, $"API adresi gecersiz: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		statusTimer.Start();
	}

    

	private async Task StartEngineAsync()
	{
		try
		{
			StopEngine();
			SetEngineUiState(isStarting: true);

			string workingDir = ResolvePath(workingDirTextBox.Text, AppContext.BaseDirectory);
			string pythonPath = ResolvePath(pythonPathTextBox.Text, workingDir);
			string scriptPath = ResolvePath(scriptPathTextBox.Text, workingDir);

			if (string.IsNullOrWhiteSpace(pythonPath) || !File.Exists(pythonPath))
			{
				var picked = PromptForPythonExecutable();
				if (string.IsNullOrWhiteSpace(picked))
				{
					MessageBox.Show(this, $"Python yolu bulunamadi: {pythonPath}", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					SetEngineUiState(isStarting: false);
					return;
				}
				pythonPath = picked;
				pythonPathTextBox.Text = picked;
				_settings.PythonPath = picked;
				SaveSettings();
			}
			if (string.IsNullOrWhiteSpace(scriptPath) || !File.Exists(scriptPath))
			{
				MessageBox.Show(this, $"main.py yolu bulunamadi: {scriptPath}", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				SetEngineUiState(isStarting: false);
				return;
			}

		var psi = new ProcessStartInfo
		{
			FileName = pythonPath,
			Arguments = $"-u \"{scriptPath}\"",
			WorkingDirectory = workingDir,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true
		};			var process = new Process
			{
				StartInfo = psi,
				EnableRaisingEvents = true
			};
			process.OutputDataReceived += EngineProcess_OutputDataReceived;
			process.ErrorDataReceived += EngineProcess_OutputDataReceived;
			process.Exited += EngineProcess_Exited;

		if (!process.Start())
		{
			AppendDebugLog("Process.Start() failed!");
			MessageBox.Show(this, "Python sureci baslatilamadi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			SetEngineUiState(isStarting: false);
			return;
		}

		AppendDebugLog($"Process started! PID: {process.Id}");
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();			_engineProcess = process;
			UpdateEngineStatusLabel(true);
			SetEngineUiState(isStarting: false, isRunning: true);
			await RefreshStatusAsync(force: true);
		}
		catch (Exception ex)
		{
			SetEngineUiState(isStarting: false);
			MessageBox.Show(this, $"Motor baslatilirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void EngineProcess_OutputDataReceived(object sender, DataReceivedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(e.Data))
		{
			return;
		}

		AppendDebugLog($"Output: {e.Data}");
		lock (_statusLock)
		{
			_lastEngineOutput = e.Data;
		}

		BeginInvoke(new Action(() => lblMessages.Text = _lastEngineOutput));
	}

	private void EngineProcess_Exited(object? sender, EventArgs e)
	{
		BeginInvoke(new Action(() =>
		{
			UpdateEngineStatusLabel(false);
		}));
	}

	private async void btnStartEngine_Click(object? sender, EventArgs e)
	{
		await StartEngineAsync();
	}



	private void StopEngine()
	{
		if (_engineProcess == null)
		{
			return;
		}

		try
		{
			if (!_engineProcess.HasExited)
			{
				_engineProcess.Kill(entireProcessTree: true);
				_engineProcess.WaitForExit(2000);
			}
		}
		catch (Exception)
		{
			// ignore failures on kill
		}
		finally
		{
			_engineProcess.Dispose();
			_engineProcess = null;
			UpdateEngineStatusLabel(false);
			SetEngineUiState(isStarting: false, isRunning: false);
		}
	}

	private void UpdateEngineStatusLabel(bool running)
	{
		// show engine status in the messages area; dedicated engine label removed
		lblMessages.Text = running ? "Motor: çalışıyor" : "Motor: durduruldu";
	}

	private void SetEngineUiState(bool isStarting = false, bool? isRunning = null)
	{
		if (btnStartEngine == null)
		{
			return;
		}

		if (isStarting)
		{
			btnStartEngine.Enabled = false;
			btnStartEngine.Text = "Motor başlatılıyor...";
			lblMessages.Text = "Motor başlatılıyor...";
			return;
		}

		btnStartEngine.Enabled = true;
		if (isRunning == true)
		{
			btnStartEngine.Text = "Motor çalışıyor";
		}
		else
		{
			btnStartEngine.Text = "🚀 Motoru çalıştır";
		}
	}

	private async void volumeEnabledCheckBox_CheckedChanged(object? sender, EventArgs e)
	{
		if (_suppressToggleEvents)
		{
			return;
		}

		UpdateToggleVisual(volumeEnabledCheckBox, VolumeToggleLabel);
		if (_apiClient == null)
		{
			return;
		}

		bool success = await InvokeApiSafe(() => _apiClient.SetVolumeEnabledAsync(volumeEnabledCheckBox.Checked), "Ses algılama için API'ye bağlanılamadı.");
		if (!success)
		{
			_suppressToggleEvents = true;
			volumeEnabledCheckBox.Checked = !volumeEnabledCheckBox.Checked;
			_suppressToggleEvents = false;
			UpdateToggleVisual(volumeEnabledCheckBox, VolumeToggleLabel);
			return;
		}

		await RefreshStatusAsync(true);
	}

	private async void brightnessEnabledCheckBox_CheckedChanged(object? sender, EventArgs e)
	{
		if (_suppressToggleEvents)
		{
			return;
		}

		UpdateToggleVisual(brightnessEnabledCheckBox, BrightnessToggleLabel);
		if (_apiClient == null)
		{
			return;
		}

		bool success = await InvokeApiSafe(() => _apiClient.SetBrightnessEnabledAsync(brightnessEnabledCheckBox.Checked), "Parlaklık algılama için API'ye bağlanılamadı.");
		if (!success)
		{
			_suppressToggleEvents = true;
			brightnessEnabledCheckBox.Checked = !brightnessEnabledCheckBox.Checked;
			_suppressToggleEvents = false;
			UpdateToggleVisual(brightnessEnabledCheckBox, BrightnessToggleLabel);
			return;
		}

		await RefreshStatusAsync(true);
	}

	private async void mediaNextEnabledCheckBox_CheckedChanged(object? sender, EventArgs e)
	{
		if (_suppressToggleEvents)
		{
			return;
		}

		UpdateToggleVisual(mediaNextEnabledCheckBox, MediaNextToggleLabel);
		if (_apiClient == null)
		{
			return;
		}

		bool success = await InvokeApiSafe(() => _apiClient.SetMediaNextEnabledAsync(mediaNextEnabledCheckBox.Checked), "Medya ileri algılama için API'ye bağlanılamadı.");
		if (!success)
		{
			_suppressToggleEvents = true;
			mediaNextEnabledCheckBox.Checked = !mediaNextEnabledCheckBox.Checked;
			_suppressToggleEvents = false;
			UpdateToggleVisual(mediaNextEnabledCheckBox, MediaNextToggleLabel);
			return;
		}

		await RefreshStatusAsync(true);
	}

	private async void mediaPreviousEnabledCheckBox_CheckedChanged(object? sender, EventArgs e)
	{
		if (_suppressToggleEvents)
		{
			return;
		}

		UpdateToggleVisual(mediaPreviousEnabledCheckBox, MediaPreviousToggleLabel);
		if (_apiClient == null)
		{
			return;
		}

		bool success = await InvokeApiSafe(() => _apiClient.SetMediaPreviousEnabledAsync(mediaPreviousEnabledCheckBox.Checked), "Medya geri algılama için API'ye bağlanılamadı.");
		if (!success)
		{
			_suppressToggleEvents = true;
			mediaPreviousEnabledCheckBox.Checked = !mediaPreviousEnabledCheckBox.Checked;
			_suppressToggleEvents = false;
			UpdateToggleVisual(mediaPreviousEnabledCheckBox, MediaPreviousToggleLabel);
			return;
		}

		await RefreshStatusAsync(true);
	}

	private async void screenshotEnabledCheckBox_CheckedChanged(object? sender, EventArgs e)
	{
		if (_suppressToggleEvents)
		{
			return;
		}

		UpdateToggleVisual(screenshotEnabledCheckBox, ScreenshotToggleLabel);
		if (_apiClient == null)
		{
			return;
		}

		bool success = await InvokeApiSafe(() => _apiClient.SetScreenshotEnabledAsync(screenshotEnabledCheckBox.Checked), "Ekran görüntüsü algılama için API'ye bağlanılamadı.");
		if (!success)
		{
			_suppressToggleEvents = true;
			screenshotEnabledCheckBox.Checked = !screenshotEnabledCheckBox.Checked;
			_suppressToggleEvents = false;
			UpdateToggleVisual(screenshotEnabledCheckBox, ScreenshotToggleLabel);
			return;
		}

		await RefreshStatusAsync(true);
	}

	private async void splitEnabledCheckBox_CheckedChanged(object? sender, EventArgs e)
	{
		if (_suppressToggleEvents)
		{
			return;
		}

		UpdateToggleVisual(splitEnabledCheckBox, SplitToggleLabel);
		if (_apiClient == null)
		{
			return;
		}

		bool success = await InvokeApiSafe(() => _apiClient.SetSplitEnabledAsync(splitEnabledCheckBox.Checked), "Pencere bölme algılama için API'ye bağlanılamadı.");
		if (!success)
		{
			_suppressToggleEvents = true;
			splitEnabledCheckBox.Checked = !splitEnabledCheckBox.Checked;
			_suppressToggleEvents = false;
			UpdateToggleVisual(splitEnabledCheckBox, SplitToggleLabel);
			return;
		}

		await RefreshStatusAsync(true);
	}

	private async void btnScreenshot_Click(object? sender, EventArgs e)
	{
		if (_apiClient == null)
		{
			return;
		}

		bool success = await InvokeApiSafe(() => _apiClient.RequestScreenshotAsync(), "Ekran görüntüsü isteği gönderilemedi.");
		if (success)
		{
			await RefreshStatusAsync(true);
		}
	}

	private void btnSaveSettings_Click(object? sender, EventArgs e)
	{
		_settings.LockMinutes = (int)lockMinutesUpDown.Value;
		_settings.LockSeconds = (int)lockSecondsUpDown.Value;
		SaveSettings();
		MessageBox.Show(this, "Ayarlar kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
	}

	private async void btnSplit_Click(object? sender, EventArgs e)
	{
		if (_apiClient == null)
		{
			return;
		}

		string? bias = splitBiasComboBox.SelectedIndex switch
		{
			1 => "left",
			2 => "right",
			_ => null
		};

		bool success = await InvokeApiSafe(() => _apiClient.RequestSplitAsync(bias), "Pencere bölme isteği gönderilemedi.");
		if (success)
		{
			await RefreshStatusAsync(true);
		}
	}

	private async void btnMerge_Click(object? sender, EventArgs e)
	{
		if (_apiClient == null)
		{
			return;
		}

		bool success = await InvokeApiSafe(() => _apiClient.RequestMergeAsync(), "Pencere birleştirme isteği gönderilemedi.");
		if (success)
		{
			await RefreshStatusAsync(true);
		}
	}

	private async void statusTimer_Tick(object? sender, EventArgs e)
	{
		await RefreshStatusAsync(force: false);
	}

	private async void btnSettings_Click(object? sender, EventArgs e)
	{
		if (_apiClient == null)
		{
			return;
		}

		if (_engineProcess == null || _engineProcess.HasExited)
		{
			await StartEngineAsync();
			if (_engineProcess == null || _engineProcess.HasExited)
			{
				return;
			}
		}

		using var settingsForm = new MotionAI(_apiClient);
		settingsForm.StartPosition = FormStartPosition.CenterParent;
		settingsForm.ShowDialog(this);
		await RefreshStatusAsync(true);
	}

	private async Task RefreshStatusAsync(bool force)
	{
		if (_apiClient == null || _isRefreshing)
		{
			return;
		}

		try
		{
			_isRefreshing = true;
			ControlStatus? status = await _apiClient.GetStatusAsync();
			if (status == null)
			{
				if (force)
				{
					lblMessages.Text = "Baglanti kurulamadi";
				}
				return;
			}

		_suppressToggleEvents = true;
		volumeEnabledCheckBox.Checked = status.VolumeEnabled;
		brightnessEnabledCheckBox.Checked = status.BrightnessEnabled;
		mediaNextEnabledCheckBox.Checked = status.MediaNextEnabled;
		mediaPreviousEnabledCheckBox.Checked = status.MediaPreviousEnabled;
		screenshotEnabledCheckBox.Checked = status.ScreenshotEnabled;
		splitEnabledCheckBox.Checked = status.SplitEnabled;
		UpdateToggleVisual(volumeEnabledCheckBox, VolumeToggleLabel);
		UpdateToggleVisual(brightnessEnabledCheckBox, BrightnessToggleLabel);
		UpdateToggleVisual(mediaNextEnabledCheckBox, MediaNextToggleLabel);
		UpdateToggleVisual(mediaPreviousEnabledCheckBox, MediaPreviousToggleLabel);
		UpdateToggleVisual(screenshotEnabledCheckBox, ScreenshotToggleLabel);
		UpdateToggleVisual(splitEnabledCheckBox, SplitToggleLabel);
		_suppressToggleEvents = false;			lblVolume.Text = $"Ses: {(status.VolumeEnabled ? "acik" : "kapali")}" + (status.VolumeActive ? " (aktif)" : string.Empty);
			lblBrightness.Text = $"Parlaklik: {(status.BrightnessEnabled ? "acik" : "kapali")}" + (status.BrightnessActive ? " (aktif)" : string.Empty);
			lblMediaNext.Text = $"Medya ileri: {(status.MediaNextEnabled ? "acik" : "kapali")}" + (status.MediaNextActive ? " (aktif)" : string.Empty);
			lblMediaPrevious.Text = $"Medya geri: {(status.MediaPreviousEnabled ? "acik" : "kapali")}" + (status.MediaPreviousActive ? " (aktif)" : string.Empty);
			lblPresence.Text = status.PresenceDetected ? "Kullanici: kamerada" : "Kullanici: yok";
			lblSplit.Text = $"Pencere: {(status.SplitActive ? "aktif" : "pasif")} | Bias: {status.SplitBias}";

			if (!string.IsNullOrWhiteSpace(status.LastScreenshot))
			{
				lblMessages.Text = $"Son ekran goruntusu: {status.LastScreenshot}";
			}
			else if (!string.IsNullOrWhiteSpace(status.Message))
			{
				lblMessages.Text = status.Message;
			}
		}
		catch (Exception ex)
		{
			if (force)
			{
				lblMessages.Text = $"Durum alinamadi: {ex.Message}";
			}
		}
		finally
		{
			_isRefreshing = false;
		}
	}

	private AppSettings LoadSettings()
	{
		try
		{
			string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
			if (!File.Exists(configPath))
			{
				return new AppSettings();
			}
			string json = File.ReadAllText(configPath);
			return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
		}
		catch
		{
			return new AppSettings();
		}
	}

	private void SaveSettings()
	{
		try
		{
			_settings.PythonPath = pythonPathTextBox.Text;
			_settings.ScriptPath = scriptPathTextBox.Text;
			_settings.WorkingDirectory = workingDirTextBox.Text;
			string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
			string json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(configPath, json);
		}
		catch
		{
			// ignore save failures
		}
	}

	private string? PromptForPythonExecutable()
	{
		using var dialog = new OpenFileDialog
		{
			Filter = "Python executable (python.exe)|python.exe",
			CheckFileExists = true,
			Title = "Python yolunu seçin"
		};
		var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		if (Directory.Exists(programFiles))
		{
			dialog.InitialDirectory = programFiles;
		}
		return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
	}

	private void EnsureWorkingDirectoryDefaults()
	{
		string resolvedWorking = ResolvePath(workingDirTextBox.Text, AppContext.BaseDirectory);
		if (!File.Exists(Path.Combine(resolvedWorking, "main.py")))
		{
			string? discovered = FindDirectoryContaining("main.py");
			if (!string.IsNullOrEmpty(discovered))
			{
				resolvedWorking = discovered;
				workingDirTextBox.Text = discovered;
				if (!Path.IsPathRooted(scriptPathTextBox.Text))
				{
					scriptPathTextBox.Text = "main.py";
				}
			}
		}

		string currentPythonPath = ResolvePath(pythonPathTextBox.Text, resolvedWorking);
		if (string.IsNullOrWhiteSpace(pythonPathTextBox.Text) || !File.Exists(currentPythonPath))
		{
			string? pythonCandidate = FindPythonExecutable(resolvedWorking);
			if (!string.IsNullOrEmpty(pythonCandidate))
			{
				pythonPathTextBox.Text = pythonCandidate;
			}
		}
	}

	private string ResolvePath(string path, string baseDirectory)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return string.Empty;
		}

		if (Path.IsPathRooted(path))
		{
			return Path.GetFullPath(path);
		}

		return Path.GetFullPath(Path.Combine(baseDirectory, path));
	}

	private string? FindDirectoryContaining(string fileName)
	{
		string? current = AppContext.BaseDirectory;
		while (!string.IsNullOrEmpty(current))
		{
			string candidate = Path.Combine(current, fileName);
			if (File.Exists(candidate))
			{
				return current;
			}
			var parent = Directory.GetParent(current)?.FullName;
			if (string.IsNullOrEmpty(parent) || string.Equals(parent, current, StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
			current = parent;
		}
		return null;
	}

	private string? FindPythonExecutable(string workingDirectory)
	{
		if (string.IsNullOrWhiteSpace(workingDirectory))
		{
			return null;
		}

		string[] candidates =
		{
			Path.Combine(workingDirectory, "venv311", "Scripts", "python.exe"),
			Path.Combine(workingDirectory, ".venv", "Scripts", "python.exe"),
			Path.Combine(workingDirectory, "venv", "Scripts", "python.exe")
		};

		foreach (string candidate in candidates)
		{
			if (File.Exists(candidate))
			{
				return candidate;
			}
		}

		return null;
	}

	private static decimal ClampToControlRange(NumericUpDown control, int value)
	{
		decimal clamped = Math.Min(control.Maximum, Math.Max(control.Minimum, value));
		return clamped;
	}

	private int GetLockDelaySeconds()
	{
		int minutes = (int)lockMinutesUpDown.Value;
		int seconds = (int)lockSecondsUpDown.Value;
		return Math.Max(0, (minutes * 60) + seconds);
	}

	private async Task PushLockDelayToEngineAsync()
	{
		if (_apiClient == null)
		{
			return;
		}

		int totalSeconds = GetLockDelaySeconds();
		await InvokeApiSafe(
			() => _apiClient.SetLockDelayAsync(TimeSpan.FromSeconds(totalSeconds)),
			"Kilit gecikmesi guncellenemedi.");
	}

	private async void LockDuration_ValueChanged(object? sender, EventArgs e)
	{
		if (_suppressLockEvents)
		{
			return;
		}

		_settings.LockMinutes = (int)lockMinutesUpDown.Value;
		_settings.LockSeconds = (int)lockSecondsUpDown.Value;
		SaveSettings();
		await PushLockDelayToEngineAsync();
	}

	private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
	{
		statusTimer.Stop();
		StopEngine();
		_apiClient?.Dispose();
	}

	private void ApplyTheme()
	{
		BackColor = SurfaceBackground;
		ForeColor = Color.White;
		Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

		headerPanel.BackColor = Color.Transparent;
		headerTitleLabel.ForeColor = Color.White;
		headerSubtitleLabel.ForeColor = Color.FromArgb(173, 181, 225);
		headerPanel.Paint -= HeaderPanel_Paint;
		headerPanel.Paint += HeaderPanel_Paint;

		var cards = new[] { configCard, toggleCard, actionsCard, statusCard };
		foreach (var panel in cards)
		{
			panel.BackColor = CardBackground;
			panel.BorderStyle = BorderStyle.None;
			panel.Paint -= CardPanel_Paint;
			panel.Paint += CardPanel_Paint;
		}

		rootLayout.BackColor = Color.Transparent;
		leftColumnLayout.BackColor = Color.Transparent;
		rightColumnLayout.BackColor = Color.Transparent;
		EnableDoubleBuffer(rootLayout);
		EnableDoubleBuffer(leftColumnLayout);
		EnableDoubleBuffer(rightColumnLayout);

		var separators = new[] { configSeparator, toggleSeparator, actionsSeparator, statusSeparator };
		foreach (var separator in separators)
		{
			separator.BackColor = AccentNeutral;
		}

		var textBoxes = new[] { pythonPathTextBox, scriptPathTextBox, workingDirTextBox };
		foreach (var textBox in textBoxes)
		{
			textBox.BackColor = Color.FromArgb(25, 30, 50);
			textBox.ForeColor = TextPrimary;
			textBox.BorderStyle = BorderStyle.Fixed3D;
			textBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
		}

		var sectionLabels = new[] { configTitleLabel, toggleTitleLabel, actionsTitleLabel, statusTitleLabel };
		foreach (var label in sectionLabels)
		{
			label.ForeColor = Color.White;
		}

		// use the messages label for engine status (engine controls removed)
		lblMessages.ForeColor = Color.FromArgb(181, 189, 228);

		var statusLabels = new[] { lblVolume, lblBrightness, lblMediaNext, lblMediaPrevious, lblPresence, lblSplit };
		foreach (var label in statusLabels)
		{
			label.ForeColor = Color.FromArgb(210, 209, 245);
		}

	StyleToggle(volumeEnabledCheckBox, VolumeToggleLabel);
	StyleToggle(brightnessEnabledCheckBox, BrightnessToggleLabel);
	StyleToggle(mediaNextEnabledCheckBox, MediaNextToggleLabel);
	StyleToggle(mediaPreviousEnabledCheckBox, MediaPreviousToggleLabel);
	StyleToggle(screenshotEnabledCheckBox, ScreenshotToggleLabel);
	StyleToggle(splitEnabledCheckBox, SplitToggleLabel);

	// engine start/stop/refresh buttons removed from UI
	StyleFilledButton(btnStartEngine, Color.FromArgb(88, 203, 137));
		StyleFilledButton(btnScreenshot, Color.FromArgb(49, 188, 246));
		StyleFilledButton(btnSplit, Color.FromArgb(126, 87, 194));
		StyleFilledButton(btnMerge, Color.FromArgb(102, 187, 106));

	splitBiasComboBox.FlatStyle = FlatStyle.Flat;
	splitBiasComboBox.BackColor = Color.FromArgb(41, 45, 69);
	splitBiasComboBox.ForeColor = Color.White;
	splitBiasComboBox.Invalidate();

	foreach (var toggle in new[] { volumeEnabledCheckBox, brightnessEnabledCheckBox, mediaNextEnabledCheckBox, mediaPreviousEnabledCheckBox, screenshotEnabledCheckBox, splitEnabledCheckBox })
	{
		toggle.Margin = new Padding(0, 0, 0, 10);
	}
}	private void StyleFilledButton(Button button, Color background)
	{
		button.FlatStyle = FlatStyle.Flat;
	button.FlatAppearance.BorderSize = 0;
	button.BackColor = background;
	button.ForeColor = Color.White;
	button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
	button.Cursor = Cursors.Hand;
	button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(background, 0.15f);
	button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(background, 0.1f);
	button.UseVisualStyleBackColor = false;
}	private void StyleToggle(CheckBox toggle, string label)
	{
	toggle.Appearance = Appearance.Button;
	toggle.FlatStyle = FlatStyle.Flat;
	toggle.FlatAppearance.BorderSize = 1;
	toggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 78, 125);
	toggle.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 105, 215);
	toggle.BackColor = Color.FromArgb(35, 39, 62);
	toggle.ForeColor = Color.FromArgb(210, 209, 245);
	toggle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
	toggle.TextAlign = ContentAlignment.MiddleLeft;
	toggle.Cursor = Cursors.Hand;
	toggle.Padding = new Padding(12, 6, 12, 6);
	toggle.UseVisualStyleBackColor = false;
	UpdateToggleVisual(toggle, label);
}private void UpdateToggleVisual(CheckBox toggle, string label)
{
	var isOn = toggle.Checked;
	toggle.Text = isOn ? $"✓ {label}" : $"◯ {label}";
	
	if (isOn)
	{
		toggle.BackColor = CardBorder;
		toggle.ForeColor = TextPrimary;
		toggle.FlatAppearance.BorderColor = AccentCyan;
		toggle.FlatAppearance.BorderSize = 2;
	}
	else
	{
		toggle.BackColor = Color.FromArgb(25, 30, 50);
		toggle.ForeColor = TextSecondary;
		toggle.FlatAppearance.BorderColor = Color.FromArgb(50, 65, 100);
		toggle.FlatAppearance.BorderSize = 1;
	}
}	private async Task<bool> InvokeApiSafe(Func<Task> apiCall, string failureMessage)
	{
		try
		{
			await apiCall();
			return true;
		}
		catch (HttpRequestException)
		{
			lblMessages.Text = failureMessage;
		}
		catch (TaskCanceledException)
		{
			lblMessages.Text = failureMessage;
		}
		catch (Exception ex)
		{
			lblMessages.Text = $"{failureMessage} ({ex.Message})";
		}
		return false;
	}

	private static void EnableDoubleBuffer(Control control)
	{
		var doubleBufferedProperty = control.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
		doubleBufferedProperty?.SetValue(control, true, null);
	}

private void CardPanel_Paint(object? sender, PaintEventArgs e)
{
	if (sender is not Panel panel)
	{
		return;
	}

	e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
	Rectangle bounds = panel.ClientRectangle;
	if (bounds.Width <= 0 || bounds.Height <= 0)
	{
		return;
	}

	bounds.Width -= 1;
	bounds.Height -= 1;
	using GraphicsPath borderPath = CreateRoundedRectangle(bounds, 16);
	
	// Glassmorphism background - semi-transparent gradient
	using var fillBrush = new LinearGradientBrush(
		bounds, 
		Color.FromArgb(85, 35, 42, 68),  // Semi-transparent dark blue
		Color.FromArgb(65, 25, 30, 52),  // Darker at bottom
		LinearGradientMode.Vertical
	);
	e.Graphics.FillPath(fillBrush, borderPath);
	
	// Accent border - cyan/purple gradient
	using var glowPath = CreateRoundedRectangle(bounds, 16);
	using var accentBrush = new LinearGradientBrush(
		bounds,
		Color.FromArgb(180, AccentCyan),
		Color.FromArgb(180, AccentPurple),
		LinearGradientMode.Horizontal
	);
	using var accentPen = new Pen(accentBrush, 2.0f);
	e.Graphics.DrawPath(accentPen, glowPath);
	
	// Inner subtle glow
	Rectangle innerBounds = bounds;
	innerBounds.Inflate(-2, -2);
	using var innerPath = CreateRoundedRectangle(innerBounds, 14);
	using var innerGlow = new Pen(Color.FromArgb(40, 255, 255, 255), 1f);
	e.Graphics.DrawPath(innerGlow, innerPath);
}

private void HeaderPanel_Paint(object? sender, PaintEventArgs e)
{
	e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
	Rectangle rect = headerPanel.ClientRectangle;
	if (rect.Width <= 0 || rect.Height <= 0)
	{
		return;
	}

	// Futuristic gradient header with neon accents
	using var brush = new LinearGradientBrush(
		rect, 
		Color.FromArgb(25, 30, 58),
		Color.FromArgb(15, 18, 38),
		LinearGradientMode.Horizontal
	);
	e.Graphics.FillRectangle(brush, rect);
	
	// Accent bottom border with gradient
	using var accentBrush = new LinearGradientBrush(
		new PointF(0, rect.Height - 2),
		new PointF(rect.Width, rect.Height - 2),
		Color.FromArgb(180, AccentCyan),
		Color.FromArgb(180, AccentPurple)
	);
	using var accentPen = new Pen(accentBrush, 2f);
	e.Graphics.DrawLine(accentPen, 0, rect.Height - 1, rect.Width, rect.Height - 1);
}

	private static GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
	{
		int diameter = radius * 2;
		Size size = new(diameter, diameter);
		Rectangle arc = new(rect.Location, size);
		GraphicsPath path = new();

		path.AddArc(arc, 180, 90);
		arc.X = rect.Right - diameter;
		path.AddArc(arc, 270, 90);
		arc.Y = rect.Bottom - diameter;
		path.AddArc(arc, 0, 90);
		arc.X = rect.Left;
		path.AddArc(arc, 90, 90);
		path.CloseFigure();
		return path;
	}

	private sealed class AppSettings
	{
		public string PythonPath { get; set; } = "..\\venv311\\Scripts\\python.exe";
		public string ScriptPath { get; set; } = "..\\main.py";
		public string WorkingDirectory { get; set; } = "..";
		public string ApiBaseUrl { get; set; } = "http://127.0.0.1:8765";
		public int LockMinutes { get; set; } = 0;
		public int LockSeconds { get; set; } = 15;
	}
}
