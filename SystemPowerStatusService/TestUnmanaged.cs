using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CppCliLibrary;
namespace SystemPowerStatusWorker
{
    public static partial class TestUnmanaged
    {

        // Old way using DllImport

        //[DllImport("sometests.dll", CharSet = CharSet.Unicode)]
        //[return: MarshalAs(UnmanagedType.BStr)]
        //public static extern string SayHello([MarshalAs(UnmanagedType.BStr)] string name);

        //[DllImport("sometests.dll", CallingConvention = CallingConvention.Cdecl)]
        //private static extern long GetSum(int num1, int num2);

        //[DllImport("sometests.dll", CallingConvention = CallingConvention.Cdecl)]
        //private static extern void PrintSum(int num1, int num2);


        // New way using LibraryImport

        [LibraryImport("sometests.dll")]
        [UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
        public static partial long GetSum(int num1, int num2);

        [LibraryImport("sometests.dll")]
        [UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
        public static partial void PrintSum(int num1, int num2);

        [LibraryImport("sometests.dll", StringMarshalling = StringMarshalling.Utf16)]
        [return: MarshalAs(UnmanagedType.BStr)]
        public static partial string SayHello([MarshalAs(UnmanagedType.BStr)] string name);

        public static void Run()
        {
            // C++ CLI
            Console.WriteLine(HelloWrapper.SayHello("Mike"));

            // LibraryImport
            Console.WriteLine($"[C++ dllexport]: GetSum(int, int): {int.MaxValue} + {int.MaxValue} = {GetSum(int.MaxValue, int.MaxValue)}");
            PrintSum(int.MaxValue, 10);
            Console.WriteLine(SayHello("Mike"));
        }
    }
}
