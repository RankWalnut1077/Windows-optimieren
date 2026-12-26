using System.Diagnostics;

namespace WindowsOptimieren;

internal sealed class PowerProfileService
{
    private const string Balanced = "SCHEME_BALANCED";
    private const string HighPerformance = "SCHEME_MIN";
    private const string PowerSaver = "SCHEME_MAX";

    public string GetActiveScheme()
    {
        var result = RunPowerCfg("/getactivescheme");
        return result.ExitCode == 0 ? result.Output.Trim() : "Energieprofil konnte nicht gelesen werden.";
    }

    public (bool Success, string Message) Apply(string profile)
    {
        string scheme = profile switch
        {
            "Gaming / Maximale Leistung" => HighPerformance,
            "Energiesparen" => PowerSaver,
            _ => Balanced
        };

        var result = RunPowerCfg($"/setactive {scheme}");
        if (result.ExitCode == 0)
            return (true, $"Profil „{profile}“ wurde aktiviert.\n\n{result.Output.Trim()}");

        if (profile == "Gaming / Maximale Leistung")
            return (false, "Windows konnte den Energiesparplan „Höchstleistung“ nicht aktivieren. " +
                "Auf manchen Geräten stellt der Hersteller nur eigene Energieprofile bereit. " +
                "Es wurden keine anderen Systemeinstellungen verändert.\n\n" + result.Output);

        return (false, "Das Energieprofil konnte nicht geändert werden.\n\n" + result.Output);
    }

    private static (int ExitCode, string Output) RunPowerCfg(string arguments)
    {
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powercfg.exe",
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                }
            };
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit(10000);
            return (process.ExitCode, string.Join(Environment.NewLine, new[] { output, error }.Where(s => !string.IsNullOrWhiteSpace(s))));
        }
        catch (Exception ex)
        {
            return (-1, ex.Message);
        }
    }
}