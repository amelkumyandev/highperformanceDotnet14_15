using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]

internal static unsafe partial class NativeMethods
{
    private const string Library = "chapter15_native";

    [DllImport(Library, EntryPoint = "chapter15_add_u32", ExactSpelling = true,
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern uint AddDll(uint sum, uint value);

    [LibraryImport(Library, EntryPoint = "chapter15_add_u32")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial uint AddGenerated(uint sum, uint value);

    [DllImport(Library, EntryPoint = "chapter15_sum_u32", ExactSpelling = true,
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern uint SumDll(uint* values, nuint length);

    [LibraryImport(Library, EntryPoint = "chapter15_sum_u32")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial uint SumGenerated(uint* values, nuint length);
}
