using Microsoft.Win32;

/// <summary>Start with Windows: the NovaSwitch value of the current user's Run key.</summary>
static class Startup
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Name = "NovaSwitch";

    public static bool Enabled
    {
        get {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(Name) != null;
        }
        set {
            using var run = Registry.CurrentUser.CreateSubKey(RunKey);
            if (value) run.SetValue(Name, $"\"{Application.ExecutablePath}\"");
            else run.DeleteValue(Name, false);
        }
    }
}
