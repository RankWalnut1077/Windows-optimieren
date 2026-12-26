namespace WindowsOptimieren;

internal sealed class MainForm : Form
{
    private readonly PowerProfileService _service = new();
    private readonly HardwareInfoService _hardwareService = new();
    private readonly ComboBox _profiles = new();
    private readonly ComboBox _deviceType = new();
    private readonly Label _current = new();
    private readonly Label _hardware = new();
    private readonly Button _apply = new();

    private static readonly string[] Profiles =
    [
        "Ausgeglichen (Empfohlen)", "Gaming / Maximale Leistung",
        "Arbeit / Produktivität", "Energiesparen"
    ];

    public MainForm()
    {
        Text = "Windows Optimieren";
        MinimumSize = new Size(720, 650);
        Size = new Size(820, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(17, 24, 39);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(26), ColumnCount = 1,
            RowCount = 9, AutoScroll = true
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        root.Controls.Add(new Label
        {
            Text = "WINDOWS OPTIMIEREN", Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(96, 165, 250), TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        _current.Text = "Aktuelles Energieprofil wird gelesen …";
        _current.Dock = DockStyle.Fill;
        _current.ForeColor = Color.Gainsboro;
        root.Controls.Add(_current, 0, 1);

        root.Controls.Add(new Label
        {
            Text = "DEIN PC ODER LAPTOP – HARDWARE-CHECK",
            Dock = DockStyle.Fill, ForeColor = Color.FromArgb(96, 165, 250),
            Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 2);

        _hardware.Dock = DockStyle.Fill;
        _hardware.ForeColor = Color.FromArgb(229, 231, 235);
        _hardware.Text = "Hardware wird beim Start erkannt …";
        root.Controls.Add(_hardware, 0, 3);

        var devicePanel = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        _deviceType.DropDownStyle = ComboBoxStyle.DropDownList;
        _deviceType.Width = 210;
        _deviceType.Items.AddRange(["Automatisch erkannt", "Desktop-PC", "Laptop"]);
        _deviceType.SelectedIndex = 0;
        _deviceType.SelectedIndexChanged += (_, _) => RefreshHardware();
        devicePanel.Controls.Add(_deviceType);
        var scan = new Button
        {
            Text = "Erneut erkennen", AutoSize = true, Height = 34,
            FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(55, 65, 81),
            ForeColor = Color.White
        };
        scan.Click += (_, _) => RefreshHardware();
        devicePanel.Controls.Add(scan);
        root.Controls.Add(devicePanel, 0, 4);

        root.Controls.Add(new Label
        {
            Text = "OPTIMIERUNGSPROFIL", Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(96, 165, 250),
            Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 5);

        _profiles.DropDownStyle = ComboBoxStyle.DropDownList;
        _profiles.Dock = DockStyle.Fill;
        _profiles.Font = new Font("Segoe UI", 12);
        _profiles.Items.AddRange(Profiles);
        _profiles.SelectedIndex = 0;
        root.Controls.Add(_profiles, 0, 6);

        var description = new Label
        {
            Dock = DockStyle.Fill, ForeColor = Color.FromArgb(209, 213, 219),
            Text = "Ausgeglichen: Windows-Standardprofil.\n" +
                "Gaming: versucht den Windows-Energiesparplan Höchstleistung zu aktivieren.\n" +
                "Arbeit: ausgewogenes Profil für zuverlässige Alltagsarbeit.\n" +
                "Energiesparen: reduziert den Energiebedarf, soweit Windows es unterstützt."
        };
        root.Controls.Add(description, 0, 7);

        _apply.Text = "PROFIL ANWENDEN";
        _apply.Dock = DockStyle.Fill;
        _apply.FlatStyle = FlatStyle.Flat;
        _apply.FlatAppearance.BorderSize = 0;
        _apply.BackColor = Color.FromArgb(37, 99, 235);
        _apply.ForeColor = Color.White;
        _apply.Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
        _apply.Click += ApplyProfile;
        root.Controls.Add(_apply, 0, 8);

        var drivers = new Button
        {
            Text = "Offizielle Treiberupdates suchen (Windows Update)",
            Dock = DockStyle.Bottom, Height = 44, FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(55, 65, 81), ForeColor = Color.White
        };
        drivers.Click += OpenDriverUpdates;
        Controls.Add(drivers);

        Shown += (_, _) => { RefreshCurrent(); RefreshHardware(); };
    }

    private void RefreshHardware()
    {
        try
        {
            var info = _hardwareService.Read();
            string type = _deviceType.SelectedIndex switch
            {
                1 => "Desktop-PC (manuell gewählt)",
                2 => "Laptop (manuell gewählt)",
                _ => info.DeviceType + " (automatisch erkannt)"
            };
            _hardware.Text = $"Gerät: {type}\nHersteller/Modell: {info.Manufacturer} {info.Model}\n" +
                $"Prozessor: {info.Processor}\nGrafik: {info.Graphics}\n" +
                $"Arbeitsspeicher: {info.Memory}\nWindows: {info.WindowsVersion}\nLaufwerk: {info.Storage}";
        }
        catch (Exception ex) { _hardware.Text = "Hardware-Erkennung nicht möglich: " + ex.Message; }
    }

    private void RefreshCurrent() => _current.Text = "Aktuell: " + _service.GetActiveScheme();

    private void OpenDriverUpdates(object? sender, EventArgs e)
    {
        var answer = MessageBox.Show(
            "Windows Update für optionale Treiberupdates öffnen? Prüfe jedes angebotene Update und installiere nur Treiber, die zu deinem Gerät gehören. Bei wichtigen Geräten vorher einen Wiederherstellungspunkt erstellen.",
            "Offizielle Treiberupdates", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        if (answer != DialogResult.Yes) return;
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "ms-settings:windowsupdate-optionalupdates", UseShellExecute = true
            });
        }
        catch (Exception ex) { MessageBox.Show("Einstellungen konnten nicht geöffnet werden: " + ex.Message); }
    }

    private void ApplyProfile(object? sender, EventArgs e)
    {
        string selected = _profiles.SelectedItem?.ToString() ?? Profiles[0];
        var answer = MessageBox.Show(
            $"Möchtest du das Profil „{selected}“ wirklich anwenden?\n\n" +
            "Es wird ausschließlich das Windows-Energieprofil geändert. " +
            "Mit „Ausgeglichen“ kannst du zurückwechseln.",
            "Änderung bestätigen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;
        _apply.Enabled = false;
        try
        {
            var result = _service.Apply(selected);
            MessageBox.Show(result.Message, result.Success ? "Fertig" : "Nicht möglich",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            RefreshCurrent();
        }
        finally { _apply.Enabled = true; }
    }
}