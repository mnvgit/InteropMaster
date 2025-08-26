#include <windows.h>
#include <iostream>
using namespace std;


extern "C" {

    // Gets battery status
    __declspec(dllexport) int GetBatteryLevel()
    {
        SYSTEM_POWER_STATUS status;
        if (GetSystemPowerStatus(&status))
            return status.BatteryLifePercent;  // returns 0–100
        return -1; // error
    }

    // Checks if battery is charging
    __declspec(dllexport) int IsCharging()
    {
        SYSTEM_POWER_STATUS status;
        if (GetSystemPowerStatus(&status))
            return (status.ACLineStatus == 1) ? 1 : 0;
        return -1; // error
    }

}