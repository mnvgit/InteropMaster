🔗 C++ Integration into C# (.NET 8 + Native DLLs + C++/CLI)</br>
</br>
This project demonstrates calling native C++ functions from C# using P/Invoke, LibraryImport, and C++/CLI wrappers.</br>
It includes math, string, and system API examples.</br></br>

📂 Project Structure</br>
sometests.dll → Math & greeting functions (GetSum, PrintSum, SayHello).</br>
batteryinfo.dll → Battery info (GetBatteryLevel, IsCharging).</br>
CppCliLibrary.dll → Managed wrapper exposing HelloWrapper.SayHello.</br>
.NET Worker → Calls both system and custom DLLs and logs output.</br></br>

🛠️ Prerequisites</br>
Windows OS</br>
Visual Studio 2022+ with:</br>
Desktop development with C++</br>
C++/CLI support</br>
.NET 8 SDK</br></br>

▶️ Build & Run</br>
1️⃣ Build Native DLLs</br>
Visual Studio: Create DLL project → add .cpp files → Build.</br>
Command-Line:</br>
cl /LD sometests.cpp /Fe:sometests.dll</br>
cl /LD batteryinfo.cpp /Fe:batteryinfo.dll</br>

2️⃣ Build C++/CLI Wrapper</br>
Open CppCliLibrary in Visual Studio → Build → produces CppCliLibrary.dll.</br>

3️⃣ Copy DLLs</br>
Copy all DLLs to .NET Worker output folder (bin/Debug/net8.0/).</br>

4️⃣ Run Worker</br>
dotnet run</br></br>

📌 Example Output</br>
Hello, Mike from C++/CLI!</br>
[C++ dllexport]: GetSum(int, int): 2147483647 + 2147483647 = 4294967294</br>
[C++ dllexport]: PrintSum(int, int): 2147483647 + 10 = 2147483657</br>
[C++ dllexport]: SayHello(name): Hello, Mike!</br>
[System DLL]: AC Line Status: Charging</br>
[CustomDll]: Battery Level: 87%</br>
[CustomDll]: Is Charging: Yes</br>
