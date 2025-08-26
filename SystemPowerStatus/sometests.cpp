#include <string>
#include <comdef.h>
#include <iostream>
using namespace std;


extern "C" {

	// Gets name and returns greeting message
    __declspec(dllexport) BSTR SayHello(BSTR name)
    {
        wstring wname(name, SysStringLen(name));
        wstring greeting = L"[C++ dllexport]: SayHello(name): Hello, " + wname + L"!";

        // Allocate new BSTR and return
        return SysAllocStringLen(greeting.c_str(), (UINT)greeting.size());
    }

	// Returns sum of two integers
    __declspec(dllexport) long long GetSum(int num1, int num2)
    {
        return static_cast<long long>(num1) + num2;
    }

    // Prints sum of two integers
    __declspec(dllexport) void PrintSum(int num1, int num2)
    {
        cout << "[C++ dllexport]: PrintSum(int, int): " << num1 << " + " << num2 << " = " << static_cast<long long>(num1) + num2 << endl;
    }
}