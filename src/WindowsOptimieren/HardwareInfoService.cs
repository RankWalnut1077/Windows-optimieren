using System.Management;

namespace WindowsOptimieren;

internal sealed record HardwareInfo(string DeviceType, string Manufacturer, string Model,
    string Processor, string Graphics, string Memory, string WindowsVersion, string Storage);

internal sealed class HardwareInfoService
{
    public HardwareInfo Read()
    {
        string manufacturer = First("SELECT Manufacturer FROM Win32_ComputerSystem", "Manufacturer");
        string model = First("SELECT Model FROM Win32_ComputerSystem", "Model");
        string cpu = First("SELECT Name FROM Win32_Processor", "Name");
        string gpu = Join("SELECT Name FROM Win32_VideoController", "Name");
        string totalMemory = First("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem", "TotalPhysicalMemory");
        string windows = First("SELECT Caption, Version FROM Win32_OperatingSystem", "Caption", "Version");
        string disk = First("SELECT Model, Size FROM Win32_DiskDrive", "Model", "Size");
        string chassis = ReadChassisTypes();
        ulong bytes = ulong.TryParse(totalMemory, out var parsed) ? parsed : 0;
        string memory = bytes > 0 ? $"{bytes / 1024d / 1024 / 1024:0.#} GB RAM" : "Nicht erkannt";
        return new HardwareInfo(IsLaptopChassis(chassis) ? "Laptop" : "Desktop-PC",
            Clean(manufacturer), Clean(model), Clean(cpu), Clean(gpu), memory, Clean(windows), Clean(disk));
    }

    private static string ReadChassisTypes()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT ChassisTypes FROM Win32_SystemEnclosure");
            foreach (ManagementObject item in searcher.Get())
            {
                if (item["ChassisTypes"] is Array values)
                    return string.Join(",", values.Cast<object>().Select(v => v.ToString()));
            }
        }
        catch { }
        return string.Empty;
    }

    private static bool IsLaptopChassis(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(v => int.TryParse(v.Trim(), out int n) ? n : 0)
            .Any(n => n is 8 or 9 or 10 or 11 or 12 or 14 or 18 or 21 or 30 or 31 or 32);

    private static string First(string query, params string[] fields)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            foreach (ManagementObject item in searcher.Get())
                return string.Join(" ", fields.Select(f => item[f]?.ToString())
                    .Where(v => !string.IsNullOrWhiteSpace(v)));
        }
        catch { }
        return "Nicht erkannt";
    }

    private static string Join(string query, string field)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            string result = string.Join(", ", searcher.Get().Cast<ManagementObject>()
                .Select(item => item[field]?.ToString()).Where(v => !string.IsNullOrWhiteSpace(v)));
            return string.IsNullOrWhiteSpace(result) ? "Nicht erkannt" : result;
        }
        catch { return "Nicht erkannt"; }
    }

    private static string Clean(string value) => string.IsNullOrWhiteSpace(value) ? "Nicht erkannt" : value;
}