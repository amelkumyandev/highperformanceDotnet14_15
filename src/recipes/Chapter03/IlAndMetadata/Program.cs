using System.Buffers.Binary;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

if (args is ["--verify-unload"])
{
    WeakReference reference = RequestUnload();
    for (int attempt = 0; reference.IsAlive && attempt < 10; attempt++)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
    if (reference.IsAlive)
        throw new InvalidOperationException("The collectible context still has a root.");
    Console.WriteLine($"Collectible context unloaded on {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}.");
    return;
}

if (ArrayAccess.ReadAt(new[] { 12, 34 }, 1) != 34 ||
    ArrayAccess.ReadAt(new[] { "pending", "ready" }, 1) != "ready")
{
    throw new InvalidOperationException("The sample returned an unexpected element.");
}

var method = typeof(ArrayAccess).GetMethod(nameof(ArrayAccess.ReadAt))!;
var methodBody = method.GetMethodBody()!;
byte[] il = methodBody.GetILAsByteArray()!;
Type[] parameters = method.GetGenericArguments();

Console.WriteLine($"MethodDef 0x{method.MetadataToken:X8}: {method}");
Console.WriteLine($"IL bytes: {Convert.ToHexString(il)}");

// This reader supports just the instructions in ArrayAccess.ReadAt.
for (int offset = 0; offset < il.Length;)
{
    int instructionOffset = offset;
    var opcode = (ILOpCode)il[offset++];
    string instruction = opcode switch
    {
        ILOpCode.Ldarg_0 => "ldarg.0",
        ILOpCode.Ldarg_1 => "ldarg.1",
        ILOpCode.Ldelem => ReadElementOperand(),
        ILOpCode.Ret => "ret",
        _ => throw new InvalidDataException($"Unexpected opcode at IL_{instructionOffset:X4}: {opcode}")
    };

    Console.WriteLine($"IL_{instructionOffset:X4}: {instruction}");

    string ReadElementOperand()
    {
        int token = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(offset, sizeof(int)));
        offset += sizeof(int);
        HandleKind kind = MetadataTokens.EntityHandle(token).Kind;
        Type operand = method.Module.ResolveType(token, null, parameters);
        if (kind != HandleKind.TypeSpecification || operand != parameters[0])
        {
            throw new InvalidDataException("The element operand should name the method's first type parameter.");
        }

        return $"ldelem !!{operand.GenericParameterPosition} (0x{token:X8}, {kind}, {operand.Name})";
    }
}

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference RequestUnload()
{
    var context = new AssemblyLoadContext("Chapter03", isCollectible: true);
    var assembly = context.LoadFromAssemblyPath(typeof(ArrayAccess).Assembly.Location);
    if (AssemblyLoadContext.GetLoadContext(assembly) != context)
        throw new InvalidOperationException("The assembly was not loaded into the collectible context.");
    var reference = new WeakReference(context, trackResurrection: true);
    context.Unload();
    return reference;
}

internal static class ArrayAccess
{
    public static T ReadAt<T>(T[] values, int index) => values[index];
}
