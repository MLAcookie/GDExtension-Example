using System.Runtime.InteropServices;

namespace CSharpExtensionExample.GodotExtensionApi;

public unsafe struct GdExtensionInterfaceFunctionPtr
{
    private GdExtensionInterfaceFunctionPtr(delegate* unmanaged[Cdecl]<void> ptr)
    {
        _ptr = ptr;
    }

    private readonly delegate* unmanaged[Cdecl]<void> _ptr;

    public void Invoke()
    {
        _ptr();
    }

    public static implicit operator GdExtensionInterfaceFunctionPtr(delegate* unmanaged[Cdecl]<void> ptr) => new(ptr);
}

public unsafe struct GdExtensionInterfaceGetProcAddress
{
    private GdExtensionInterfaceGetProcAddress(delegate* unmanaged[Cdecl]<byte*, delegate* unmanaged[Cdecl]<void>> ptr)
    {
        _ptr = ptr;
    }

    private delegate* unmanaged[Cdecl]<byte*, delegate* unmanaged[Cdecl]<void>> _ptr;

    public delegate* unmanaged[Cdecl]<void> Invoke(string pFunctionName)
    {
        return _ptr((byte*)Marshal.StringToHGlobalAnsi(pFunctionName));
    }

    public static implicit operator GdExtensionInterfaceGetProcAddress(
        delegate* unmanaged[Cdecl]<byte*, delegate* unmanaged[Cdecl]<void>> ptr) => new(ptr);
}

public unsafe struct GdExtensionInitializeCallback
{
    private GdExtensionInitializeCallback(delegate* unmanaged[Cdecl]<void*, GdExtensionInitializationLevel, void> ptr)
    {
        _ptr = ptr;
    }

    private delegate* unmanaged[Cdecl]<void*, GdExtensionInitializationLevel, void> _ptr;

    public static implicit operator GdExtensionInitializeCallback(
        delegate* unmanaged[Cdecl]<void*, GdExtensionInitializationLevel, void> ptr) => new(ptr);
}

public unsafe struct GdExtensionDeinitializeCallback
{
    private GdExtensionDeinitializeCallback(delegate* unmanaged[Cdecl]<void*, GdExtensionInitializationLevel, void> ptr)
    {
        _ptr = ptr;
    }

    private delegate* unmanaged[Cdecl]<void*, GdExtensionInitializationLevel, void> _ptr;

    public static implicit operator GdExtensionDeinitializeCallback(
        delegate* unmanaged[Cdecl]<void*, GdExtensionInitializationLevel, void> ptr) => new(ptr);
}

public unsafe struct GdExtensionClassCreateInstance
{
    private GdExtensionClassCreateInstance(delegate* unmanaged[Cdecl]<void*, GdExtensionObjectPtr> ptr)
    {
        _ptr = ptr;
    }

    private delegate* unmanaged[Cdecl]<void*, GdExtensionObjectPtr> _ptr;

    public static implicit operator GdExtensionClassCreateInstance(
        delegate* unmanaged[Cdecl]<void*, GdExtensionObjectPtr> ptr) => new(ptr);
}

public unsafe struct GdExtensionClassFreeInstance
{
    private GdExtensionClassFreeInstance(delegate* unmanaged[Cdecl]<void*, GdExtensionClassInstancePtr, void> ptr)
    {
        _ptr = ptr;
    }

    private delegate* unmanaged[Cdecl]<void*, GdExtensionClassInstancePtr, void> _ptr;

    public static implicit operator GdExtensionClassFreeInstance(
        delegate* unmanaged[Cdecl]<void*, GdExtensionClassInstancePtr, void> ptr) => new(ptr);
}