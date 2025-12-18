using System.Runtime.InteropServices;

namespace CSharpExtensionExample.GodotExtensionApi;

public struct GdExtensionBool
{
    private GdExtensionBool(byte value)
    {
        _value = value;
    }

    private byte _value;

    public static implicit operator GdExtensionBool(byte value) => new(value);
    public static implicit operator GdExtensionBool(bool b) => new(b ? (byte)1 : (byte)0);
}

public unsafe struct GdExtensionClassLibraryPtr
{
    private GdExtensionClassLibraryPtr(void* ptr)
    {
        _ptr = ptr;
    }

    private readonly void* _ptr;

    public static implicit operator GdExtensionClassLibraryPtr(void* ptr) => new(ptr);
    public static implicit operator void*(GdExtensionClassLibraryPtr ptr) => ptr._ptr;
}

public unsafe struct GdExtensionObjectPtr
{
    private GdExtensionObjectPtr(void* ptr)
    {
        _ptr = ptr;
    }

    private readonly void* _ptr;

    public static implicit operator GdExtensionObjectPtr(void* ptr) => new(ptr);
    public static implicit operator void*(GdExtensionObjectPtr ptr) => ptr._ptr;
}

public unsafe struct GdExtensionClassInstancePtr
{
    private GdExtensionClassInstancePtr(void* ptr)
    {
        _ptr = ptr;
    }

    private readonly void* _ptr;

    public bool IsNull() => _ptr == null;
    public static implicit operator GdExtensionClassInstancePtr(void* ptr) => new(ptr);
    public static implicit operator void*(GdExtensionClassInstancePtr ptr) => ptr._ptr;
}

public unsafe struct StringName : IDisposable
{
    private StringName(string str)
    {
        From(str);
    }

    public static delegate* unmanaged[Cdecl]<StringName*, byte*, GdExtensionBool, void> ConstructPtr;
    public static delegate* unmanaged[Cdecl]<StringName*, void> DestructPtr;

    public static implicit operator StringName(string str) => new(str);

    private void* _ptr = null;

    private void From(string str)
    {
        fixed (StringName* pThis = &this)
        {
            ConstructPtr(pThis, (byte*)Marshal.StringToHGlobalAnsi(str), false);
        }
    }

    public void Dispose()
    {
        fixed (StringName* pThis = &this)
        {
            DestructPtr(pThis);
        }
    }
}