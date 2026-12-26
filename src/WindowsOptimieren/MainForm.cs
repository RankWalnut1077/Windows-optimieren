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
    private readonly Button _scan = new();
    private readonly Button _drivers = new();

    private static readonly string[] Profiles =
    [
        "Ausgeglichen (Empfohlen)", "Gaming / Maximale Leistung",
        "Arbeit / Produktivität", "Energiesparen"
    ];

    public MainForm()
    {
        Text = "Windows Optimieren";
        MinimumSize = new Size(700, 650);
        Size = new Size(820, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(17, 24, 39);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(26), ColumnCount = 1,
            RowCount = 10, AutoScroll = true
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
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
        _deviceType.SelectedIndexChanged += async (_, _) => await RefreshHardwareAsync();
        devicePanel.Controls.Add(_deviceType);

        _scan.Text = "Erneut erkennen";
        _scan.AutoSize = true;
        _scan.Height = 34;
        StyleSecondaryButton(_scan);
        _scan.Click += async (_, _) => await RefreshHardwareAsync();
        devicePanel.Controls.Add(_scan);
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

        root.Controls.Add(new Label
        {
            Dock = DockStyle.Fill, ForeColor = Color.FromArgb(209, 213, 219),
            Text = "Ausgeglichen und Arbeit: Windows-Standardprofil. Gaming: Windows-Profil „Höchstleistung“, falls verfügbar. " +
                "Energiesparen: Windows-Profil „Energiesparmodus“, falls verfügbar. Die tatsächliche Leistung hängt auch von Hardware, " +
                "Temperatur und Hersteller-Einstellungen ab. Auf Laptops kann Höchstleistung mehr Wärme und Stromverbrauch verursachen.",
            AutoEllipsis = true
        }, 0, 7);

        _apply.Text = "PROFIL ANWENDEN";
        _apply.Dock = DockStyle.Fill;
        _apply.FlatStyle = FlatStyle.Flat;
        _apply.FlatAppearance.BorderSize = 0;
        _apply.BackColor = Color.FromArgb(37, 99, 235);
        _apply.ForeColor = Color.White;
        _apply.Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
        _apply.Click += ApplyProfile;
        root.Controls.Add(_apply, 0, 8);

        _drivers.Text = "Offizielle Treiberupdates suchen (Windows Update)";
        _drivers.Dock = DockStyle.Fill;
        StyleSecondaryButton(_drivers);
        _drivers.Click += OpenDriverUpdates;
        root.Controls.Add(_drivers, 0, 9);

        Shown += async (_, _) =>
        {
            await RefreshCurrentAsync();
            await RefreshHardwareAsync();
        };
    }

    private static void StyleSecondaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(75, 85, 99);
        button.BackColor = Color.FromArgb(55, 65, 81);
        button.ForeColor = Color.White;
    }

    private async Task RefreshHardwareAsync()
    {
        _scan.Enabled = false;
        _hardware.Text = "Hardware wird geprüft …";
        try
        {
            var info = await Task.Run(() => _hardwareService.Read());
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
        catch (Exception ex)
        {
            _hardware.Text = "Hardware-Erkennung nicht möglich: " + ex.Message;
        }
        finally { _scan.Enabled = true; }
    }

    private async Task RefreshCurrentAsync()
    {
        _current.Text = "Aktuelles Energieprofil wird gelesen …";
        string active = await Task.Run(() => _service.GetActiveScheme());
        _current.Text = "Aktuell: " + active;
    }

    private void OpenDriverUpdates(object? sender, EventArgs e)
    {
        var answer = MessageBox.Show(
            "Windows Update für optionale Treiberupdates öffnen? Installiere nur Updates, die ausdrücklich zu deinem Gerät passen. " +
            "Bei Problemen kannst du den Treiber über den Geräte-Manager zurücksetzen. Die App installiert Treiber derzeit nicht selbst.",
            "Offizielle Treiberupdates", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        if (answer != DialogResult.Yes) return;
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "ms-settings:windowsupdate-optionalupdates", UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show("Einstellungen konnten nicht geöffnet werden: " + ex.Message,
                "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void ApplyProfile(object? sender, EventArgs e)
    {
        string selected = _profiles.SelectedItem?.ToString() ?? Profiles[0];
        var answer = MessageBox.Show(
            $"Möchtest du das Profil „{selected}“ wirklich anwenden?\n\n" +
            "Es wird ausschließlich der Windows-Energiesparplan geändert. Mit „Ausgeglichen“ kannst du zum Standardprofil zurückkehren. " +
            "Falls Windows den gewählten Plan nicht unterstützt, bleibt das bisherige Profil aktiv.",
            "Änderung bestätigen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        _apply.Enabled = false;
        _apply.Text = "WIRD ANGEWENDET …";
        try
        {
            var result = await Task.Run(() => _service.Apply(selected));
            MessageBox.Show(result.Message, result.Success ? "Fertig" : "Nicht möglich",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            await RefreshCurrentAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Beim Anwenden ist ein unerwarteter Fehler aufgetreten: " + ex.Message,
                "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _apply.Enabled = true;
            _apply.Text = "PROFIL ANWENDEN";
        }
    }
}
