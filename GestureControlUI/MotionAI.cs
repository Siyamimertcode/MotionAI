using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestureControlUI;

internal sealed class MotionAI : Form
{
	private readonly ControlApiClient? _apiClient;
	private bool _isLoading;
	private bool _suppressEvents;
	private Label _statusLabel = null!;
	private Label _connectionLabel = null!;
	private CheckBox _volumeSwitch = null!;
	private CheckBox _brightnessSwitch = null!;
	private CheckBox _mediaNextSwitch = null!;
	private CheckBox _mediaPreviousSwitch = null!;
	private CheckBox _screenshotSwitch = null!;

	private static readonly Color Surface = Color.FromArgb(11, 13, 23);
	private static readonly Color Card = Color.FromArgb(18, 22, 40);
	private static readonly Color CardBorder = Color.FromArgb(45, 60, 120);
	private static readonly Color Accent = Color.FromArgb(100, 220, 255);
	private static readonly Color TextPrimary = Color.FromArgb(245, 245, 250);
	private static readonly Color TextSecondary = Color.FromArgb(176, 185, 220);

	public MotionAI(ControlApiClient? apiClient)
	{
		_apiClient = apiClient;
		InitializeUi();
		ApplyTheme();
		Shown += async (_, _) => await LoadStatusAsync();
	}

	private void InitializeUi()
	{
		SuspendLayout();
		Text = "MotionAI";
		ClientSize = new Size(860, 780);
		MinimumSize = new Size(860, 780);
		FormBorderStyle = FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		StartPosition = FormStartPosition.CenterParent;
		BackColor = Surface;
		Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

		var header = new Panel
		{
			Dock = DockStyle.Top,
			Height = 124,
			Padding = new Padding(24, 20, 24, 20)
		};

		var title = new Label
		{
			AutoSize = true,
			Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point),
			ForeColor = TextPrimary,
			Location = new Point(24, 16),
			Text = "MotionAI"
		};

		var subtitle = new Label
		{
			AutoSize = true,
			MaximumSize = new Size(760, 0),
			Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
			ForeColor = TextSecondary,
			Location = new Point(26, 60),
			Text = "Algılama sistemlerini açıp kapatın. Değişiklikler motor tarafına anında uygulanır."
		};

		_connectionLabel = new Label
		{
			AutoSize = true,
			Anchor = AnchorStyles.Top | AnchorStyles.Right,
			Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point),
			ForeColor = Accent,
			Location = new Point(640, 24),
			Text = "Bağlantı bekleniyor"
		};

		header.Controls.Add(title);
		header.Controls.Add(subtitle);
		header.Controls.Add(_connectionLabel);

		var content = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 1,
			Padding = new Padding(24, 0, 24, 24)
		};
		content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
		content.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));

		var card = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Card,
			Padding = new Padding(24)
		};
		card.Paint += Card_Paint;

		var sectionTitle = new Label
		{
			AutoSize = true,
			Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point),
			ForeColor = TextPrimary,
			Text = "Algılama Sistemleri"
		};

		var sectionSubtitle = new Label
		{
			AutoSize = true,
			ForeColor = TextSecondary,
			Location = new Point(0, 30),
			MaximumSize = new Size(760, 0),
			Text = "1, 2 ve diğer kısayollarla yönetilen algılamaları buradan kalıcı olarak açıp kapatabilirsiniz."
		};

		var rowsLayout = new TableLayoutPanel
		{
			Dock = DockStyle.Top,
			Location = new Point(0, 74),
			ColumnCount = 1,
			AutoSize = true,
			Padding = new Padding(0, 14, 0, 0)
		};

		_volumeSwitch = CreateSwitchRow(rowsLayout, "Sol eli algıla", "Ses kontrolünü yönetir.");
		_volumeSwitch.CheckedChanged += volumeSwitch_CheckedChanged;
		_brightnessSwitch = CreateSwitchRow(rowsLayout, "Sağ eli algıla", "Parlaklık kontrolünü yönetir.");
		_brightnessSwitch.CheckedChanged += brightnessSwitch_CheckedChanged;
		_mediaNextSwitch = CreateSwitchRow(rowsLayout, "Medya ileri algıla", "Sonraki parçaya geçişi yönetir.");
		_mediaNextSwitch.CheckedChanged += mediaNextSwitch_CheckedChanged;
		_mediaPreviousSwitch = CreateSwitchRow(rowsLayout, "Medya geri algıla", "Önceki parçaya geçişi yönetir.");
		_mediaPreviousSwitch.CheckedChanged += mediaPreviousSwitch_CheckedChanged;
		_screenshotSwitch = CreateSwitchRow(rowsLayout, "Ekran görüntüsü algıla", "İki el açık kalınca ekran görüntüsü alır.");
		_screenshotSwitch.CheckedChanged += screenshotSwitch_CheckedChanged;

		card.Controls.Add(rowsLayout);
		card.Controls.Add(sectionSubtitle);
		card.Controls.Add(sectionTitle);

		var footer = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.Transparent
		};

		_statusLabel = new Label
		{
			AutoSize = true,
			ForeColor = TextSecondary,
			Location = new Point(4, 26),
			Text = "Hazır"
		};

		var closeButton = new Button
		{
			Anchor = AnchorStyles.Top | AnchorStyles.Right,
			BackColor = Accent,
			FlatStyle = FlatStyle.Flat,
			ForeColor = Surface,
			Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
			Text = "Kapat",
			Size = new Size(140, 42),
			Location = new Point(676, 14),
			Cursor = Cursors.Hand
		};
		closeButton.FlatAppearance.BorderSize = 0;
		closeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 235, 255);
		closeButton.Click += (_, _) => Close();

		footer.Controls.Add(_statusLabel);
		footer.Controls.Add(closeButton);

		content.Controls.Add(card, 0, 0);
		content.Controls.Add(footer, 0, 1);

		Controls.Add(content);
		Controls.Add(header);
		ResumeLayout(false);
	}

	private CheckBox CreateSwitchRow(Control parent, string title, string description)
	{
		var row = new Panel
		{
			Dock = DockStyle.Top,
			Height = 78,
			BackColor = Color.FromArgb(22, 26, 45),
			Margin = new Padding(0, 0, 0, 12),
			Padding = new Padding(18, 14, 18, 14)
		};

		var rowTitle = new Label
		{
			AutoSize = true,
			Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point),
			ForeColor = TextPrimary,
			Location = new Point(18, 12),
			Text = title
		};

		var rowDescription = new Label
		{
			AutoSize = true,
			Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point),
			ForeColor = TextSecondary,
			Location = new Point(18, 36),
			MaximumSize = new Size(560, 0),
			Text = description
		};

		var toggle = new CheckBox
		{
			Appearance = Appearance.Button,
			AutoSize = false,
			FlatStyle = FlatStyle.Flat,
			Size = new Size(118, 34),
			Anchor = AnchorStyles.Top | AnchorStyles.Right,
			Location = new Point(604, 22),
			TextAlign = ContentAlignment.MiddleCenter,
			Cursor = Cursors.Hand,
			BackColor = Color.FromArgb(28, 33, 56),
			ForeColor = TextSecondary,
			Padding = new Padding(0)
		};
		toggle.FlatAppearance.BorderSize = 1;
		toggle.FlatAppearance.BorderColor = Color.FromArgb(60, 70, 110);
		StyleSwitch(toggle, false);

		row.Controls.Add(rowDescription);
		row.Controls.Add(rowTitle);
		row.Controls.Add(toggle);
		parent.Controls.Add(row);
		parent.Controls.SetChildIndex(row, 0);
		return toggle;
	}

	private async Task LoadStatusAsync()
	{
		if (_apiClient == null)
		{
			SetUnavailable("API istemcisi hazır değil");
			return;
		}

		_isLoading = true;
		SetSwitchesEnabled(false);
		_connectionLabel.Text = "Durum yükleniyor...";

		try
		{
			ControlStatus? status = await _apiClient.GetStatusAsync();
			if (status == null)
			{
				SetUnavailable("Motor bağlantısı yok");
				return;
			}

			_suppressEvents = true;
			_volumeSwitch.Checked = status.VolumeEnabled;
			_brightnessSwitch.Checked = status.BrightnessEnabled;
			_mediaNextSwitch.Checked = status.MediaNextEnabled;
			_mediaPreviousSwitch.Checked = status.MediaPreviousEnabled;
			_screenshotSwitch.Checked = status.ScreenshotEnabled;
			_suppressEvents = false;

			RefreshSwitchVisuals();
			SetSwitchesEnabled(true);
			_connectionLabel.Text = "Motor bağlantısı aktif";
			_statusLabel.Text = BuildStatusText(status);
		}
		catch (Exception ex)
		{
			SetUnavailable($"Durum alınamadı: {ex.Message}");
		}
		finally
		{
			_isLoading = false;
		}
	}

	private string BuildStatusText(ControlStatus status)
	{
		return $"Ses {StateText(status.VolumeEnabled)} | Parlaklık {StateText(status.BrightnessEnabled)} | Medya ileri {StateText(status.MediaNextEnabled)} | Medya geri {StateText(status.MediaPreviousEnabled)} | Ekran görüntüsü {StateText(status.ScreenshotEnabled)}";
	}

	private static string StateText(bool enabled) => enabled ? "açık" : "kapalı";

	private void SetUnavailable(string message)
	{
		_connectionLabel.Text = message;
		_statusLabel.Text = message;
		SetSwitchesEnabled(false);
	}

	private void SetSwitchesEnabled(bool enabled)
	{
		_volumeSwitch.Enabled = enabled;
		_brightnessSwitch.Enabled = enabled;
		_mediaNextSwitch.Enabled = enabled;
		_mediaPreviousSwitch.Enabled = enabled;
		_screenshotSwitch.Enabled = enabled;
	}

	private void RefreshSwitchVisuals()
	{
		StyleSwitch(_volumeSwitch, _volumeSwitch.Checked);
		StyleSwitch(_brightnessSwitch, _brightnessSwitch.Checked);
		StyleSwitch(_mediaNextSwitch, _mediaNextSwitch.Checked);
		StyleSwitch(_mediaPreviousSwitch, _mediaPreviousSwitch.Checked);
		StyleSwitch(_screenshotSwitch, _screenshotSwitch.Checked);
	}

	private void StyleSwitch(CheckBox toggle, bool isOn)
	{
		toggle.Text = isOn ? "Açık" : "Kapalı";
		toggle.BackColor = isOn ? CardBorder : Color.FromArgb(28, 33, 56);
		toggle.ForeColor = isOn ? TextPrimary : TextSecondary;
		toggle.FlatAppearance.BorderColor = isOn ? Accent : Color.FromArgb(60, 70, 110);
		toggle.FlatAppearance.BorderSize = isOn ? 2 : 1;
	}

	private async Task ApplyToggleAsync(CheckBox toggle, Func<bool, Task> setter, string successMessage, string failureMessage)
	{
		if (_suppressEvents || _isLoading || _apiClient == null)
		{
			return;
		}

		bool desired = toggle.Checked;
		StyleSwitch(toggle, desired);

		try
		{
			await setter(desired);
			_statusLabel.Text = successMessage;
		}
		catch
		{
			_suppressEvents = true;
			toggle.Checked = !desired;
			_suppressEvents = false;
			StyleSwitch(toggle, !desired);
			_statusLabel.Text = failureMessage;
		}
	}

	private async void volumeSwitch_CheckedChanged(object? sender, EventArgs e)
	{
		// Volume detection is toggled via keyboard ('1') in the engine.
		// To keep UI behavior identical to the shortcut, invoke the toggle endpoint
		// and then refresh the status from the engine so the UI stays in sync.
		if (_suppressEvents || _isLoading || _apiClient == null)
		{
			return;
		}

		bool desired = _volumeSwitch.Checked;
		StyleSwitch(_volumeSwitch, desired);
		try
		{
			await _apiClient.ToggleVolumeAsync();
			_statusLabel.Text = "Ses algılama güncellendi";
			await LoadStatusAsync();
		}
		catch
		{
			_suppressEvents = true;
			_volumeSwitch.Checked = !desired;
			_suppressEvents = false;
			StyleSwitch(_volumeSwitch, !desired);
			_statusLabel.Text = "Ses algılama güncellenemedi";
		}
	}

	private async void brightnessSwitch_CheckedChanged(object? sender, EventArgs e)
	{
		// Brightness detection is toggled via keyboard ('2') in the engine.
		// Use the same toggle endpoint so UI switches behave like the shortcut.
		if (_suppressEvents || _isLoading || _apiClient == null)
		{
			return;
		}

		bool desired = _brightnessSwitch.Checked;
		StyleSwitch(_brightnessSwitch, desired);
		try
		{
			await _apiClient.ToggleBrightnessAsync();
			_statusLabel.Text = "Parlaklık algılama güncellendi";
			await LoadStatusAsync();
		}
		catch
		{
			_suppressEvents = true;
			_brightnessSwitch.Checked = !desired;
			_suppressEvents = false;
			StyleSwitch(_brightnessSwitch, !desired);
			_statusLabel.Text = "Parlaklık algılama güncellenemedi";
		}
	}

	private async void mediaNextSwitch_CheckedChanged(object? sender, EventArgs e)
	{
		await ApplyToggleAsync(_mediaNextSwitch, value => _apiClient!.SetMediaNextEnabledAsync(value), "Medya ileri güncellendi", "Medya ileri güncellenemedi");
	}

	private async void mediaPreviousSwitch_CheckedChanged(object? sender, EventArgs e)
	{
		await ApplyToggleAsync(_mediaPreviousSwitch, value => _apiClient!.SetMediaPreviousEnabledAsync(value), "Medya geri güncellendi", "Medya geri güncellenemedi");
	}

	private async void screenshotSwitch_CheckedChanged(object? sender, EventArgs e)
	{
		await ApplyToggleAsync(_screenshotSwitch, value => _apiClient!.SetScreenshotEnabledAsync(value), "Ekran görüntüsü algılama güncellendi", "Ekran görüntüsü algılama güncellenemedi");
	}

	private void ApplyTheme()
	{
		BackColor = Surface;
		ForeColor = TextPrimary;
	}

	private void Card_Paint(object? sender, PaintEventArgs e)
	{
		if (sender is not Panel panel)
		{
			return;
		}

		e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
		Rectangle rect = panel.ClientRectangle;
		if (rect.Width <= 0 || rect.Height <= 0)
		{
			return;
		}

		rect.Width -= 1;
		rect.Height -= 1;
		int radius = 18;
		int diameter = radius * 2;
		using GraphicsPath path = new();
		path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
		path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
		path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
		path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
		path.CloseFigure();

		using var fill = new LinearGradientBrush(rect, Color.FromArgb(85, 25, 30, 52), Color.FromArgb(68, 18, 22, 40), LinearGradientMode.Vertical);
		e.Graphics.FillPath(fill, path);
		using var pen = new Pen(CardBorder, 1.5f);
		e.Graphics.DrawPath(pen, path);
	}
}