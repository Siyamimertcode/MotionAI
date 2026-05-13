using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GestureControlUI;

partial class MainForm
{
	/// <summary>
	///  Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

	/// <summary>
	///  Clean up any resources being used.
	/// </summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null))
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>
	///  Required method for Designer support - do not modify
	///  the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
		components = new Container();
		headerPanel = new Panel();
		logoPictureBox = new PictureBox();
		headerSubtitleLabel = new Label();
		headerTitleLabel = new Label();
		rootLayout = new TableLayoutPanel();
		leftColumnLayout = new TableLayoutPanel();
		configCard = new Panel();
		lockSecondsUpDown = new NumericUpDown();
		lockSecondsLabel = new Label();
		lockMinutesUpDown = new NumericUpDown();
		lockMinutesLabel = new Label();
		configSeparator = new Panel();
		configTitleLabel = new Label();
		workingDirTextBox = new TextBox();
		workingDirLabel = new Label();
		scriptPathTextBox = new TextBox();
		scriptPathLabel = new Label();
		pythonPathTextBox = new TextBox();
		pythonPathLabel = new Label();
		toggleCard = new Panel();
		btnSettings = new Button();
		btnSaveSettings = new Button();
		toggleSeparator = new Panel();
		toggleTitleLabel = new Label();
		brightnessEnabledCheckBox = new CheckBox();
	volumeEnabledCheckBox = new CheckBox();
	mediaNextEnabledCheckBox = new CheckBox();
	mediaPreviousEnabledCheckBox = new CheckBox();
	screenshotEnabledCheckBox = new CheckBox();
	splitEnabledCheckBox = new CheckBox();
	actionsCard = new Panel();
		actionsSeparator = new Panel();
		actionsTitleLabel = new Label();
		btnStartEngine = new Button();
		btnMerge = new Button();
		splitBiasComboBox = new ComboBox();
		splitBiasLabel = new Label();
		btnSplit = new Button();
		btnScreenshot = new Button();
		rightColumnLayout = new TableLayoutPanel();
		statusCard = new Panel();
		statusTitleLabel = new Label();
		statusSeparator = new Panel();
		lblMessages = new Label();
		lblSplit = new Label();
		lblPresence = new Label();
		lblMediaPrevious = new Label();
		lblMediaNext = new Label();
		lblBrightness = new Label();
		lblVolume = new Label();
		statusTimer = new System.Windows.Forms.Timer(components);
		headerPanel.SuspendLayout();
		rootLayout.SuspendLayout();
		leftColumnLayout.SuspendLayout();
		((ISupportInitialize)lockSecondsUpDown).BeginInit();
		((ISupportInitialize)lockMinutesUpDown).BeginInit();
		configCard.SuspendLayout();
		toggleCard.SuspendLayout();
		actionsCard.SuspendLayout();
		rightColumnLayout.SuspendLayout();
		statusCard.SuspendLayout();
		SuspendLayout();
		// 
		// headerPanel
		// 
		headerPanel.BackColor = Color.FromArgb(35, 38, 58);
		headerPanel.Controls.Add(logoPictureBox);
		headerPanel.Controls.Add(headerSubtitleLabel);
		headerPanel.Controls.Add(headerTitleLabel);
		headerPanel.Dock = DockStyle.Top;
		headerPanel.Location = new Point(0, 0);
		headerPanel.Name = "headerPanel";
		headerPanel.Padding = new Padding(24, 18, 24, 18);
		headerPanel.Size = new Size(1120, 128);
		headerPanel.TabIndex = 0;
		// 
		// logoPictureBox
		// 
		logoPictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		logoPictureBox.Image = UiAssets.LoadLogoImage();
		logoPictureBox.Location = new Point(24, 8);
		logoPictureBox.Name = "logoPictureBox";
		logoPictureBox.Size = new Size(112, 112);
		logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
		logoPictureBox.TabIndex = 2;
		logoPictureBox.TabStop = false;
		// 
		// headerSubtitleLabel
		// 
		headerSubtitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		headerSubtitleLabel.AutoSize = true;
		headerSubtitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
		headerSubtitleLabel.ForeColor = Color.FromArgb(173, 181, 225);
		headerSubtitleLabel.Location = new Point(164, 76);
		headerSubtitleLabel.MaximumSize = new Size(900, 0);
		headerSubtitleLabel.Name = "headerSubtitleLabel";
		headerSubtitleLabel.Size = new Size(420, 15);
		headerSubtitleLabel.TabIndex = 1;
		headerSubtitleLabel.Text = "Motion AI ile ekrana dokunmadan bilgisayarınızı hareketlerinizle yönetin.";
		// 
		// headerTitleLabel
		// 
		headerTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		headerTitleLabel.AutoSize = true;
		headerTitleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
		headerTitleLabel.ForeColor = Color.White;
		headerTitleLabel.Location = new Point(160, 30);
		headerTitleLabel.Name = "headerTitleLabel";
		headerTitleLabel.Size = new Size(142, 32);
		headerTitleLabel.TabIndex = 0;
		headerTitleLabel.Text = "Motion AI";
		// 
		// rootLayout
		// 
		rootLayout.BackColor = Color.FromArgb(20, 22, 37);
		rootLayout.ColumnCount = 2;
		rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52.5F));
		rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47.5F));
		rootLayout.Controls.Add(leftColumnLayout, 0, 0);
		rootLayout.Controls.Add(rightColumnLayout, 1, 0);
		rootLayout.Dock = DockStyle.Fill;
		rootLayout.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
		rootLayout.Location = new Point(0, 128);
	rootLayout.Name = "rootLayout";
		rootLayout.Padding = new Padding(24, 18, 24, 24);
	rootLayout.RowCount = 1;
	rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
	rootLayout.Size = new Size(1120, 796);
	rootLayout.TabIndex = 1;
		// 
		// leftColumnLayout
		// 
	leftColumnLayout.ColumnCount = 1;
	leftColumnLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
	leftColumnLayout.Controls.Add(toggleCard, 0, 0);
	leftColumnLayout.Dock = DockStyle.Fill;
		leftColumnLayout.Margin = new Padding(0, 0, 12, 0);
	leftColumnLayout.Location = new Point(27, 23);
	leftColumnLayout.Name = "leftColumnLayout";
	leftColumnLayout.RowCount = 1;
	leftColumnLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
	leftColumnLayout.Size = new Size(563, 749);
	leftColumnLayout.TabIndex = 0;
		// 
		// configCard
		// 
	configCard.BackColor = Color.FromArgb(33, 36, 56);
	configCard.BorderStyle = BorderStyle.None;
	configCard.Controls.Add(btnStartEngine);
	configCard.Controls.Add(workingDirTextBox);
	configCard.Controls.Add(workingDirLabel);
	configCard.Controls.Add(scriptPathTextBox);
	configCard.Controls.Add(scriptPathLabel);
	configCard.Controls.Add(pythonPathTextBox);
	configCard.Controls.Add(pythonPathLabel);
	configCard.Controls.Add(configSeparator);
	configCard.Controls.Add(configTitleLabel);
	configCard.Dock = DockStyle.Fill;
	configCard.Location = new Point(0, 0);
	configCard.Margin = new Padding(0, 0, 0, 20);
	configCard.Name = "configCard";
	configCard.Padding = new Padding(18, 18, 18, 22);
	configCard.Size = new Size(479, 354);
	configCard.TabIndex = 0;
		// 
		// configSeparator
		// 
		configSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		configSeparator.BackColor = Color.FromArgb(64, 70, 102);
		configSeparator.Location = new Point(24, 46);
		configSeparator.Name = "configSeparator";
		configSeparator.Size = new Size(517, 1);
		configSeparator.TabIndex = 6;
		// 
		// configTitleLabel
		// 
		configTitleLabel.AutoSize = true;
		configTitleLabel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
		configTitleLabel.ForeColor = Color.White;
		configTitleLabel.Location = new Point(21, 18);
		configTitleLabel.Name = "configTitleLabel";
		configTitleLabel.Size = new Size(110, 20);
		configTitleLabel.TabIndex = 0;
		configTitleLabel.Text = "Motor ayarları";
		// 
		// workingDirTextBox
		// 
		workingDirTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		workingDirTextBox.Location = new Point(24, 168);
		workingDirTextBox.Name = "workingDirTextBox";
		workingDirTextBox.Size = new Size(517, 23);
		workingDirTextBox.TabIndex = 5;
		// 
		// workingDirLabel
		// 
		workingDirLabel.AutoSize = true;
		workingDirLabel.ForeColor = Color.FromArgb(173, 181, 225);
		workingDirLabel.Location = new Point(21, 148);
		workingDirLabel.Name = "workingDirLabel";
		workingDirLabel.Size = new Size(132, 15);
		workingDirLabel.TabIndex = 4;
		workingDirLabel.Text = "Çalışma klasörü (cwd)";
		// 
		// scriptPathTextBox
		// 
		scriptPathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		scriptPathTextBox.Location = new Point(24, 126);
		scriptPathTextBox.Name = "scriptPathTextBox";
		scriptPathTextBox.Size = new Size(517, 23);
		scriptPathTextBox.TabIndex = 3;
		// 
		// scriptPathLabel
		// 
		scriptPathLabel.AutoSize = true;
		scriptPathLabel.ForeColor = Color.FromArgb(173, 181, 225);
		scriptPathLabel.Location = new Point(21, 106);
		scriptPathLabel.Name = "scriptPathLabel";
		scriptPathLabel.Size = new Size(111, 15);
		scriptPathLabel.TabIndex = 2;
		scriptPathLabel.Text = "Main script (main.py)";
		// 
		// pythonPathTextBox
		// 
		pythonPathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		pythonPathTextBox.Location = new Point(24, 84);
		pythonPathTextBox.Name = "pythonPathTextBox";
		pythonPathTextBox.Size = new Size(517, 23);
		pythonPathTextBox.TabIndex = 1;
		// 
		// pythonPathLabel
		// 
	pythonPathLabel.AutoSize = true;
	pythonPathLabel.ForeColor = Color.FromArgb(173, 181, 225);
	pythonPathLabel.Location = new Point(21, 64);
	pythonPathLabel.Name = "pythonPathLabel";
	pythonPathLabel.Size = new Size(118, 15);
	pythonPathLabel.TabIndex = 0;
	pythonPathLabel.Text = "Python çalıştırılabilir";
	// 
		// btnStartEngine
		// 
	btnStartEngine.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
	btnStartEngine.BackColor = Color.FromArgb(100, 220, 255); // AccentCyan
	btnStartEngine.FlatAppearance.BorderSize = 0;
	btnStartEngine.FlatStyle = FlatStyle.Flat;
	btnStartEngine.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
	btnStartEngine.ForeColor = Color.FromArgb(11, 13, 23); // DarkBackground for good contrast
	btnStartEngine.Location = new Point(24, 300);
	btnStartEngine.Name = "btnStartEngine";
	btnStartEngine.Size = new Size(431, 41);
	btnStartEngine.TabIndex = 6;
	btnStartEngine.Text = "🚀 Motoru çalıştır";
	btnStartEngine.UseVisualStyleBackColor = false;
	btnStartEngine.Click += btnStartEngine_Click;
		// lockMinutesLabel
		lockMinutesLabel.AutoSize = true;
		lockMinutesLabel.ForeColor = Color.FromArgb(173, 181, 225);
		lockMinutesLabel.Location = new Point(24, 370);
		lockMinutesLabel.Name = "lockMinutesLabel";
		lockMinutesLabel.Size = new Size(121, 15);
		lockMinutesLabel.TabIndex = 6;
		lockMinutesLabel.Text = "Kilitleme (dakika)";
		// lockMinutesUpDown
		lockMinutesUpDown.BackColor = Color.FromArgb(40, 44, 65);
		lockMinutesUpDown.ForeColor = Color.White;
		lockMinutesUpDown.Location = new Point(24, 390);
		lockMinutesUpDown.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
		lockMinutesUpDown.Name = "lockMinutesUpDown";
		lockMinutesUpDown.Size = new Size(100, 23);
		lockMinutesUpDown.TabIndex = 7;
		lockMinutesUpDown.TextAlign = HorizontalAlignment.Center;
		// lockSecondsLabel
		lockSecondsLabel.AutoSize = true;
		lockSecondsLabel.ForeColor = Color.FromArgb(173, 181, 225);
		lockSecondsLabel.Location = new Point(140, 370);
		lockSecondsLabel.Name = "lockSecondsLabel";
		lockSecondsLabel.Size = new Size(116, 15);
		lockSecondsLabel.TabIndex = 8;
		lockSecondsLabel.Text = "Kilitleme (saniye)";
		// lockSecondsUpDown
		lockSecondsUpDown.BackColor = Color.FromArgb(40, 44, 65);
		lockSecondsUpDown.ForeColor = Color.White;
		lockSecondsUpDown.Location = new Point(140, 390);
		lockSecondsUpDown.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
		lockSecondsUpDown.Name = "lockSecondsUpDown";
		lockSecondsUpDown.Size = new Size(100, 23);
		lockSecondsUpDown.TabIndex = 9;
		lockSecondsUpDown.TextAlign = HorizontalAlignment.Center;
		lockSecondsUpDown.Value = new decimal(new int[] { 15, 0, 0, 0 });
		// btnSaveSettings
		btnSaveSettings.BackColor = Color.FromArgb(80, 90, 130);
		btnSaveSettings.FlatAppearance.BorderSize = 0;
		btnSaveSettings.FlatStyle = FlatStyle.Flat;
		btnSaveSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
		btnSaveSettings.ForeColor = Color.White;
		btnSaveSettings.Location = new Point(260, 388);
		btnSaveSettings.Name = "btnSaveSettings";
		btnSaveSettings.Size = new Size(110, 27);
		btnSaveSettings.TabIndex = 12;
		btnSaveSettings.Text = "💾 Kaydet";
		btnSaveSettings.UseVisualStyleBackColor = false;
		btnSaveSettings.Click += btnSaveSettings_Click;
	// 
	// toggleCard
		// 
		toggleCard.BackColor = Color.FromArgb(33, 36, 56);
	toggleCard.BorderStyle = BorderStyle.None;
		toggleCard.Controls.Add(lockSecondsUpDown);
		toggleCard.Controls.Add(lockSecondsLabel);
		toggleCard.Controls.Add(lockMinutesUpDown);
		toggleCard.Controls.Add(lockMinutesLabel);
		toggleCard.Controls.Add(btnSaveSettings);
		toggleCard.Controls.Add(btnSettings);
	toggleCard.Controls.Add(splitEnabledCheckBox);
	toggleCard.Controls.Add(screenshotEnabledCheckBox);
	toggleCard.Controls.Add(mediaPreviousEnabledCheckBox);
	toggleCard.Controls.Add(mediaNextEnabledCheckBox);
	toggleCard.Controls.Add(brightnessEnabledCheckBox);
	toggleCard.Controls.Add(volumeEnabledCheckBox);
	toggleCard.Controls.Add(toggleSeparator);
	toggleCard.Controls.Add(toggleTitleLabel);
	toggleCard.Dock = DockStyle.Fill;
	toggleCard.Location = new Point(0, 0);
	toggleCard.Margin = new Padding(0);
	toggleCard.Name = "toggleCard";
	toggleCard.Padding = new Padding(18, 18, 18, 22);
	toggleCard.Size = new Size(563, 749);
	toggleCard.TabIndex = 0;
		// 
		// btnSettings
		// 
		btnSettings.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		btnSettings.BackColor = Color.FromArgb(100, 220, 255);
		btnSettings.FlatAppearance.BorderSize = 0;
		btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 235, 255);
		btnSettings.FlatStyle = FlatStyle.Flat;
		btnSettings.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
		btnSettings.ForeColor = Color.FromArgb(11, 13, 23);
		btnSettings.Location = new Point(24, 685);
		btnSettings.Name = "btnSettings";
		btnSettings.Size = new Size(515, 41);
		btnSettings.TabIndex = 11;
		btnSettings.Text = "⚙ Ayarlar";
		btnSettings.UseVisualStyleBackColor = false;
		btnSettings.Cursor = Cursors.Hand;
		btnSettings.Click += btnSettings_Click;
		// 
		// toggleSeparator
		// 
		toggleSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		toggleSeparator.BackColor = Color.FromArgb(64, 70, 102);
		toggleSeparator.Location = new Point(24, 46);
		toggleSeparator.Name = "toggleSeparator";
		toggleSeparator.Size = new Size(520, 1);
		toggleSeparator.TabIndex = 4;
		// 
		// toggleTitleLabel
		// 
		toggleTitleLabel.AutoSize = true;
		toggleTitleLabel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
		toggleTitleLabel.ForeColor = Color.White;
		toggleTitleLabel.Location = new Point(21, 18);
		toggleTitleLabel.Name = "toggleTitleLabel";
		toggleTitleLabel.Size = new Size(148, 20);
		toggleTitleLabel.TabIndex = 0;
		toggleTitleLabel.Text = "Algılama ayarları";
		// 
		// brightnessEnabledCheckBox
		// 
		brightnessEnabledCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		brightnessEnabledCheckBox.ForeColor = Color.FromArgb(220, 225, 245);
		brightnessEnabledCheckBox.Location = new Point(24, 60);
		brightnessEnabledCheckBox.Name = "brightnessEnabledCheckBox";
		brightnessEnabledCheckBox.Size = new Size(515, 40);
		brightnessEnabledCheckBox.TabIndex = 1;
		brightnessEnabledCheckBox.Text = "Sağ eli algıla";
		brightnessEnabledCheckBox.UseVisualStyleBackColor = true;
		brightnessEnabledCheckBox.CheckedChanged += brightnessEnabledCheckBox_CheckedChanged;
		// 
		// volumeEnabledCheckBox
		// 
		volumeEnabledCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		volumeEnabledCheckBox.ForeColor = Color.FromArgb(220, 225, 245);
		volumeEnabledCheckBox.Location = new Point(24, 110);
		volumeEnabledCheckBox.Name = "volumeEnabledCheckBox";
		volumeEnabledCheckBox.Size = new Size(515, 40);
		volumeEnabledCheckBox.TabIndex = 0;
		volumeEnabledCheckBox.Text = "Sol eli algıla";
		volumeEnabledCheckBox.UseVisualStyleBackColor = true;
		volumeEnabledCheckBox.CheckedChanged += volumeEnabledCheckBox_CheckedChanged;
		// 
		// mediaNextEnabledCheckBox
		// 
		mediaNextEnabledCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		mediaNextEnabledCheckBox.ForeColor = Color.FromArgb(220, 225, 245);
		mediaNextEnabledCheckBox.Location = new Point(24, 160);
		mediaNextEnabledCheckBox.Name = "mediaNextEnabledCheckBox";
		mediaNextEnabledCheckBox.Size = new Size(515, 40);
		mediaNextEnabledCheckBox.TabIndex = 2;
		mediaNextEnabledCheckBox.Text = "Medya ileri algıla";
		mediaNextEnabledCheckBox.UseVisualStyleBackColor = true;
		mediaNextEnabledCheckBox.CheckedChanged += mediaNextEnabledCheckBox_CheckedChanged;
		// 
		// mediaPreviousEnabledCheckBox
		// 
		mediaPreviousEnabledCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		mediaPreviousEnabledCheckBox.ForeColor = Color.FromArgb(220, 225, 245);
		mediaPreviousEnabledCheckBox.Location = new Point(24, 210);
		mediaPreviousEnabledCheckBox.Name = "mediaPreviousEnabledCheckBox";
		mediaPreviousEnabledCheckBox.Size = new Size(515, 40);
		mediaPreviousEnabledCheckBox.TabIndex = 3;
		mediaPreviousEnabledCheckBox.Text = "Medya geri algıla";
		mediaPreviousEnabledCheckBox.UseVisualStyleBackColor = true;
		mediaPreviousEnabledCheckBox.CheckedChanged += mediaPreviousEnabledCheckBox_CheckedChanged;
		// 
		// screenshotEnabledCheckBox
		// 
		screenshotEnabledCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		screenshotEnabledCheckBox.ForeColor = Color.FromArgb(220, 225, 245);
		screenshotEnabledCheckBox.Location = new Point(24, 260);
		screenshotEnabledCheckBox.Name = "screenshotEnabledCheckBox";
		screenshotEnabledCheckBox.Size = new Size(515, 40);
		screenshotEnabledCheckBox.TabIndex = 4;
		screenshotEnabledCheckBox.Text = "Ekran görüntüsü algıla";
		screenshotEnabledCheckBox.UseVisualStyleBackColor = true;
		screenshotEnabledCheckBox.CheckedChanged += screenshotEnabledCheckBox_CheckedChanged;
		// 
		// splitEnabledCheckBox
		// 
		splitEnabledCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		splitEnabledCheckBox.ForeColor = Color.FromArgb(220, 225, 245);
		splitEnabledCheckBox.Location = new Point(24, 310);
		splitEnabledCheckBox.Name = "splitEnabledCheckBox";
		splitEnabledCheckBox.Size = new Size(515, 40);
		splitEnabledCheckBox.TabIndex = 5;
		splitEnabledCheckBox.Text = "Pencere bölme algıla";
		splitEnabledCheckBox.UseVisualStyleBackColor = true;
		splitEnabledCheckBox.CheckedChanged += splitEnabledCheckBox_CheckedChanged;
	// 
	// actionsCard
		// 
	actionsCard.BackColor = Color.FromArgb(33, 36, 56);
	actionsCard.BorderStyle = BorderStyle.None;
	actionsCard.Controls.Add(splitBiasComboBox);
	actionsCard.Controls.Add(splitBiasLabel);
	actionsCard.Controls.Add(btnMerge);
	actionsCard.Controls.Add(btnSplit);
	actionsCard.Controls.Add(btnScreenshot);
	actionsCard.Controls.Add(actionsSeparator);
	actionsCard.Controls.Add(actionsTitleLabel);
		actionsCard.Dock = DockStyle.Fill;
		actionsCard.Location = new Point(0, 336);
		actionsCard.Margin = new Padding(0);
		actionsCard.Name = "actionsCard";
		actionsCard.Padding = new Padding(18, 18, 18, 22);
		actionsCard.Size = new Size(563, 214);
		actionsCard.TabIndex = 2;
		// 
		// actionsSeparator
		// 
		actionsSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		actionsSeparator.BackColor = Color.FromArgb(64, 70, 102);
		actionsSeparator.Location = new Point(24, 46);
		actionsSeparator.Name = "actionsSeparator";
		actionsSeparator.Size = new Size(520, 1);
		actionsSeparator.TabIndex = 6;
		// 
		// actionsTitleLabel
		// 
		actionsTitleLabel.AutoSize = true;
		actionsTitleLabel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
		actionsTitleLabel.ForeColor = Color.White;
		actionsTitleLabel.Location = new Point(21, 18);
		actionsTitleLabel.Name = "actionsTitleLabel";
		actionsTitleLabel.Size = new Size(121, 20);
		actionsTitleLabel.TabIndex = 5;
		actionsTitleLabel.Text = "Hızlı işlemler";
		// 
		// btnMerge
		// 
		// 
		// btnMerge
		// 
		btnMerge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnMerge.Location = new Point(303, 148);
		btnMerge.Name = "btnMerge";
		btnMerge.Size = new Size(236, 32);
		btnMerge.TabIndex = 5;
		btnMerge.Text = "Pencereleri birleştir";
		btnMerge.UseVisualStyleBackColor = true;
		btnMerge.Click += btnMerge_Click;
		// 
		// splitBiasComboBox
		// 
		splitBiasComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		splitBiasComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
		splitBiasComboBox.FormattingEnabled = true;
		splitBiasComboBox.Items.AddRange(new object[] { "Otomatik", "Sol geniş", "Sağ geniş" });
		splitBiasComboBox.Location = new Point(156, 228);
		splitBiasComboBox.Name = "splitBiasComboBox";
		splitBiasComboBox.Size = new Size(262, 23);
		splitBiasComboBox.TabIndex = 7;
		splitBiasComboBox.SelectedIndex = 0;
		// 
		// splitBiasLabel
		// 
		splitBiasLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		splitBiasLabel.AutoSize = true;
		splitBiasLabel.ForeColor = Color.FromArgb(173, 181, 225);
		splitBiasLabel.Location = new Point(24, 206);
		splitBiasLabel.Name = "splitBiasLabel";
		splitBiasLabel.Size = new Size(64, 15);
		splitBiasLabel.TabIndex = 6;
		splitBiasLabel.Text = "Bölme tipi";
		// 
		// btnSplit
		// 
		btnSplit.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		btnSplit.Location = new Point(24, 148);
		btnSplit.Name = "btnSplit";
		btnSplit.Size = new Size(236, 32);
		btnSplit.TabIndex = 4;
		btnSplit.Text = "Pencereleri böl";
		btnSplit.UseVisualStyleBackColor = true;
		btnSplit.Click += btnSplit_Click;
		// 
		// btnScreenshot
		// 
		btnScreenshot.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		btnScreenshot.Location = new Point(24, 104);
		btnScreenshot.Name = "btnScreenshot";
		btnScreenshot.Size = new Size(520, 32);
		btnScreenshot.TabIndex = 3;
		btnScreenshot.Text = "Ekran görüntüsü al";
		btnScreenshot.UseVisualStyleBackColor = true;
		btnScreenshot.Click += btnScreenshot_Click;
		// 
		// rightColumnLayout
		// 
	rightColumnLayout.ColumnCount = 1;
	rightColumnLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
	rightColumnLayout.Controls.Add(configCard, 0, 0);
	rightColumnLayout.Controls.Add(statusCard, 0, 1);
	rightColumnLayout.Dock = DockStyle.Fill;
	rightColumnLayout.Location = new Point(606, 23);
	rightColumnLayout.Name = "rightColumnLayout";
	rightColumnLayout.RowCount = 2;
	rightColumnLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
	rightColumnLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
	rightColumnLayout.Size = new Size(479, 749);
	rightColumnLayout.TabIndex = 1;
		// 

		// 
		// statusCard
		// 
		statusCard.BackColor = Color.FromArgb(33, 36, 56);
		statusCard.BorderStyle = BorderStyle.None;
		statusCard.Controls.Add(statusSeparator);
		statusCard.Controls.Add(statusTitleLabel);
		statusCard.Controls.Add(lblMessages);
		statusCard.Controls.Add(lblSplit);
		statusCard.Controls.Add(lblPresence);
		statusCard.Controls.Add(lblMediaPrevious);
		statusCard.Controls.Add(lblMediaNext);
		statusCard.Controls.Add(lblBrightness);
		statusCard.Controls.Add(lblVolume);
	statusCard.Dock = DockStyle.Fill;
	statusCard.Location = new Point(0, 374);
	statusCard.Margin = new Padding(0);
	statusCard.Name = "statusCard";
	statusCard.Padding = new Padding(18, 18, 18, 22);
	statusCard.Size = new Size(479, 375);
	statusCard.TabIndex = 1;
		// 
		// statusTitleLabel
		// 
		statusTitleLabel.AutoSize = true;
		statusTitleLabel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
		statusTitleLabel.ForeColor = Color.White;
		statusTitleLabel.Location = new Point(21, 18);
		statusTitleLabel.Name = "statusTitleLabel";
		statusTitleLabel.Size = new Size(115, 20);
		statusTitleLabel.TabIndex = 6;
		statusTitleLabel.Text = "Durum panosu";
		// 
		// statusSeparator
		// 
		statusSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		statusSeparator.BackColor = Color.FromArgb(64, 70, 102);
		statusSeparator.Location = new Point(24, 46);
		statusSeparator.Name = "statusSeparator";
		statusSeparator.Size = new Size(430, 1);
		statusSeparator.TabIndex = 5;
		// 
		// lblMessages
		// 
		lblMessages.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		lblMessages.ForeColor = Color.FromArgb(173, 181, 225);
		lblMessages.Location = new Point(21, 200);
		lblMessages.Name = "lblMessages";
		lblMessages.Size = new Size(434, 96);
		lblMessages.TabIndex = 4;
		lblMessages.Text = "Mesaj yok";
		// 
		// lblSplit
		// 
		lblSplit.AutoSize = true;
		lblSplit.ForeColor = Color.FromArgb(210, 209, 245);
		lblSplit.Location = new Point(21, 168);
		lblSplit.Name = "lblSplit";
		lblSplit.Size = new Size(169, 15);
		lblSplit.TabIndex = 3;
		lblSplit.Text = "Pencere: pasif  |  Bias: even";

		// lblMediaNext
		// 
		lblMediaNext.AutoSize = true;
		lblMediaNext.ForeColor = Color.FromArgb(210, 209, 245);
		lblMediaNext.Location = new Point(21, 96);
		lblMediaNext.Name = "lblMediaNext";
		lblMediaNext.Size = new Size(162, 15);
		lblMediaNext.TabIndex = 5;
		lblMediaNext.Text = "Medya ileri: bilinmiyor";
		// 
		// lblMediaPrevious
		// 
		lblMediaPrevious.AutoSize = true;
		lblMediaPrevious.ForeColor = Color.FromArgb(210, 209, 245);
		lblMediaPrevious.Location = new Point(21, 118);
		lblMediaPrevious.Name = "lblMediaPrevious";
		lblMediaPrevious.Size = new Size(162, 15);
		lblMediaPrevious.TabIndex = 6;
		lblMediaPrevious.Text = "Medya geri: bilinmiyor";
		// 
		// lblPresence
		// 
		lblPresence.AutoSize = true;
		lblPresence.ForeColor = Color.FromArgb(210, 209, 245);
		lblPresence.Location = new Point(21, 142);
		lblPresence.Name = "lblPresence";
		lblPresence.Size = new Size(131, 15);
		lblPresence.TabIndex = 2;
		lblPresence.Text = "Kullanıcı: bilinmiyor";
		// 
		// lblBrightness
		// 
		lblBrightness.AutoSize = true;
		lblBrightness.ForeColor = Color.FromArgb(210, 209, 245);
		lblBrightness.Location = new Point(21, 74);
		lblBrightness.Name = "lblBrightness";
		lblBrightness.Size = new Size(141, 15);
		lblBrightness.TabIndex = 1;
		lblBrightness.Text = "Parlaklık: bilinmiyor";
		// 
		// lblVolume
		// 
		lblVolume.AutoSize = true;
		lblVolume.ForeColor = Color.FromArgb(210, 209, 245);
		lblVolume.Location = new Point(21, 56);
		lblVolume.Name = "lblVolume";
		lblVolume.Size = new Size(130, 15);
		lblVolume.TabIndex = 0;
		lblVolume.Text = "Ses: bilinmiyor";
		// 
		// statusTimer
		// 
		statusTimer.Interval = 1000;
		statusTimer.Tick += statusTimer_Tick;
		// 
		// MainForm
		// 
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.FromArgb(20, 22, 37);
		ClientSize = new Size(1120, 820);
		Controls.Add(rootLayout);
		Controls.Add(headerPanel);
		Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
		ForeColor = Color.White;
		MinimumSize = new Size(1140, 860);
		Name = "MainForm";
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Motion AI";
		FormClosing += MainForm_FormClosing;
		Load += MainForm_Load;
		headerPanel.ResumeLayout(false);
		headerPanel.PerformLayout();
		rootLayout.ResumeLayout(false);
		leftColumnLayout.ResumeLayout(false);
		configCard.ResumeLayout(false);
		configCard.PerformLayout();
		toggleCard.ResumeLayout(false);
		actionsCard.ResumeLayout(false);
		actionsCard.PerformLayout();
		rightColumnLayout.ResumeLayout(false);

		statusCard.ResumeLayout(false);
		statusCard.PerformLayout();
		((ISupportInitialize)lockMinutesUpDown).EndInit();
		((ISupportInitialize)lockSecondsUpDown).EndInit();
		ResumeLayout(false);
	}

	#endregion

	private Panel headerPanel;
	private PictureBox logoPictureBox;
	private Label headerSubtitleLabel;
	private Label headerTitleLabel;
	private TableLayoutPanel rootLayout;
	private TableLayoutPanel leftColumnLayout;
	private Panel configCard;
	private Panel configSeparator;
	private Label configTitleLabel;
	private TextBox workingDirTextBox;
	private Label workingDirLabel;
	private TextBox scriptPathTextBox;
	private Label scriptPathLabel;
	private TextBox pythonPathTextBox;
	private Label pythonPathLabel;
	private Panel toggleCard;
	private Panel toggleSeparator;
	private Label toggleTitleLabel;
	private CheckBox brightnessEnabledCheckBox;
	private CheckBox volumeEnabledCheckBox;
	private CheckBox mediaNextEnabledCheckBox;
	private CheckBox mediaPreviousEnabledCheckBox;
	private CheckBox screenshotEnabledCheckBox;
	private CheckBox splitEnabledCheckBox;
	private Panel actionsCard;
	private Panel actionsSeparator;
	private Label actionsTitleLabel;
	private ComboBox splitBiasComboBox;
	private Label splitBiasLabel;
	private Button btnSplit;
	private Button btnStartEngine;
	private Button btnScreenshot;
	private Button btnMerge;
	private Label lockMinutesLabel;
	private NumericUpDown lockMinutesUpDown;
	private Label lockSecondsLabel;
	private NumericUpDown lockSecondsUpDown;
	private TableLayoutPanel rightColumnLayout;

	private Panel statusCard;
	private Label statusTitleLabel;
	private Panel statusSeparator;
	private Label lblMessages;
	private Label lblSplit;
	private Label lblPresence;
	private Label lblBrightness;
	private Label lblVolume;
	private Label lblMediaNext;
	private Label lblMediaPrevious;
	private System.Windows.Forms.Timer statusTimer;
	private Button btnSaveSettings;
	private Button btnSettings;
}
