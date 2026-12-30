using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace SAM.Core
{
    public static class WindowsSupport
    {
        public const string Requirement = "仅支持 x64 版 Windows 10（2004 或更新版本）和 Windows 11。";

        public static bool IsSupported()
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041) ||
                RuntimeInformation.OSArchitecture != Architecture.X64)
            {
                return false;
            }

            // Windows Server 与桌面版可能共用同一内部版本号。
            var installationType = Registry.GetValue(
                @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion", "InstallationType", null);
            return installationType is "Client";
        }
    }
}
