using Microsoft.Extensions.Hosting;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SystemPowerStatusWorker
{
    [StructLayout(LayoutKind.Sequential)]
    public struct SYSTEM_POWER_STATUS
    {
        public byte ACLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte Reserved1;
        public int BatteryLifeTime;
        public int BatteryFullLifeTime;
    }

    // Testing P/Invoke using LibraryImport and DllImport with system DLL and custom DLL
    public partial class SystemPowerStatusService : BackgroundService
    {
        //[DllImport("kernel32.dll")]
        //public static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS sps);

        //[DllImport("batteryinfo.dll", CallingConvention = CallingConvention.Cdecl)]
        //private static extern int GetBatteryLevel();

        //[DllImport("batteryinfo.dll", CallingConvention = CallingConvention.Cdecl)]
        //private static extern int IsCharging();


        // GetSystemPowerStatus from existing system DLL
        [LibraryImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static partial bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS sps);

        // GetBatteryLevel and IsCharging from custom DLL
        [LibraryImport("batteryinfo.dll")]
        [UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
        public static partial int GetBatteryLevel();

        // IsCharging from custom DLL
        [LibraryImport("batteryinfo.dll")]
        [UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
        public static partial int IsCharging();


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                GetSystemPowerStatus(out SYSTEM_POWER_STATUS sps);
                Console.WriteLine($"[System DLL]: AC Line Status: {(sps.ACLineStatus == 1 ? "Charging" : "Not Charging")}");

                int batteryLevel = GetBatteryLevel();
                int isCharging = IsCharging();

                Console.WriteLine($"[CustomDll]: Battery Level: {batteryLevel}%");
                Console.WriteLine($"[CustomDll]: Is Charging: {(isCharging == 1 ? "Yes" : "No")}");

                // Wait for a while before the next check
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
