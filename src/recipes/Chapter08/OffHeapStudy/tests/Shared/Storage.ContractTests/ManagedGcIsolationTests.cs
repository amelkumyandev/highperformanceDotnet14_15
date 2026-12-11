using System.Reflection;
using ManagedVsOffHeap.BinaryTtlCache.Managed;

namespace Storage.ContractTests;

public sealed class ManagedGcIsolationTests
{
    [Fact]
    public void ManagedApplicationHasNoNativeMemoryDependencyOrUnsafeCompilation()
    {
        Assembly assembly = typeof(ManagedBinaryTtlCache).Assembly;
        Assert.DoesNotContain(
            assembly.GetReferencedAssemblies(),
            static reference => reference.Name is "NativeMemory.Core" or "System.Runtime.InteropServices");

        string root = FindRepositoryRoot();
        string projectPath = Path.Combine(
            root,
            "src",
            "BinaryTtlCache",
            "ManagedGc",
            "BinaryTtlCache.ManagedGc.csproj");
        string project = File.ReadAllText(projectPath);
        Assert.Contains("<AllowUnsafeBlocks>false</AllowUnsafeBlocks>", project, StringComparison.Ordinal);
        Assert.DoesNotContain("NativeMemory.Core", project, StringComparison.Ordinal);

        string storageDirectory = Path.GetDirectoryName(projectPath)!;
        string[] storageSources =
        [
            "ManagedBinaryTtlCache.cs",
            "ManagedSlabPage.cs",
            "CacheEntry.cs",
        ];
        string[] forbiddenTokens =
        [
            "NativeMemory.",
            "Marshal.",
            "GCHandle",
            "MemoryMarshal",
            "Unsafe.",
            "unsafe ",
            "stackalloc",
            "DllImport",
            "LibraryImport",
        ];
        foreach (string sourceName in storageSources)
        {
            string source = File.ReadAllText(Path.Combine(storageDirectory, sourceName));
            foreach (string token in forbiddenTokens)
            {
                Assert.DoesNotContain(token, source, StringComparison.Ordinal);
            }
        }
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "ManagedVsOffHeap.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate ManagedVsOffHeap.sln.");
    }
}
