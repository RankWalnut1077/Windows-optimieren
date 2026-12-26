using System.Diagnostics;

namespace WindowsOptimieren;

internal sealed class PowerProfileService
{
    // Use the documented built-in power-scheme GUIDs instead of ambiguous aliases.
    private const string Balanced = "381b4222-f694-41f0-9685-ff5bb260df2e";
    private const string HighPerformance = "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c";
    private const string PowerSaver = "a1841308-3541-4fab-bc81-f71556f20b4a";

    public string GetActiveScheme()
    {
        var result = RunPowerCfg("/getactivescheme");
        if (result.ExitCode != 0)
            return "Energieprofil konnte nicht gelesen werden: " + result.Output;
        return string.IsNullOrWhiteSpace(result.Output)
            ? "Aktives Energieprofil wurde von Windows nicht gemeldet."
            : result.Output.Trim();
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
        {
            var verify = RunPowerCfg("/getactivescheme");
            if (verify.ExitCode == 0 && verify.Output.Contains(scheme, StringComparison.OrdinalIgnoreCase))
                return (true, $"Profil „{profile}“ wurde aktiviert und von Windows bestätigt.\n\n{verify.Output.Trim()}");

            return (true, $"Windows hat den Aktivierungsbefehl angenommen. Die Rückprüfung war nicht eindeutig.\n\n{verify.Output}");
        }

        string explanation = profile switch
        {
            "Gaming / Maximale Leistung" =>
                "Windows oder der Gerätehersteller unterstützt diesen Energiesparplan auf diesem Gerät möglicherweise nicht. " +
                "Auf vielen modernen Laptops ist das normale oder herstellereigene Profil vorgesehen.",
            "Energiesparen" =>
                "Dieser Energiesparplan ist auf manchen modernen Geräten nicht verfügbar.",
            _ =>
                "Windows konnte den ausgeglichenen Energiesparplan nicht aktivieren."
        };

        return (false, explanation + "\n\nEs wurden keine weiteren Systemeinstellungen verändert.\n" + result.Output);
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
            Task<string> stdout = process.StandardOutput.ReadToEndAsync();
            Task<string> stderr = process.StandardError.ReadToEndAsync();

            if (!process.WaitForExit(10000))
            {
                try { process.Kill(entireProcessTree: true); }
                catch { /* The process may have exited between the timeout and Kill. */ }
                process.WaitForExit();
                return (-1, "powercfg.exe hat nicht rechtzeitig geantwortet und wurde beendet.");
            }

            Task.WaitAll(stdout, stderr);
            string output = string.Join(Environment.NewLine,
                new[] { stdout.Result, stderr.Result }.Where(s => !string.IsNullOrWhiteSpace(s)));
            return (process.ExitCode, output);
        }
        catch (Exception ex)
        {
            return (-1, ex.Message);
        }
    }
}
