using System.Runtime.InteropServices;

namespace CSharpExtensionExample.GodotExtensionApi;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct GdExtensionInitialization
{
    public GdExtensionInitializationLevel MinimumInitializationLevel;
    public void* Userdata;
    public GdExtensionInitializeCallback Initialize;
    public GdExtensionDeinitializeCallback Deinitialize;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct GdExtensionGodotVersion2
{
    public uint Major;
    public uint Minor;
    public uint Patch;
    public uint Hex;
    public byte* Status;
    public byte* Build;
    public byte* Hash;
    public ulong Timestamp;
    private byte* _string;
    public string String => Marshal.PtrToStringAnsi((nint)_string);
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct GdExtensionClassCreationInfo2
{
    public GdExtensionBool IsVirtual;
    public GdExtensionBool IsAbstract;
    public GdExtensionBool IsExposed;
    private nint SetFunc;
    private nint GetFunc;
    private nint GetPropertyListFunc;
    private nint FreePropertyListFunc;
    private nint PropertyCanRevertFunc;
    private nint PropertyGetRevertFunc;
    private nint ValidatePropertyFunc;
    private nint NotificationFunc;
    private nint ToStringFunc;
    private nint ReferenceFunc;
    private nint UnreferenceFunc;
    public GdExtensionClassCreateInstance CreateInstanceFunc;
    public GdExtensionClassFreeInstance FreeInstanceFunc;
    private nint RecreateInstanceFunc;
    private nint GetVirtualFunc;
    private nint GetVirtualCallDataFunc;
    private nint CallVirtualWithDataFunc;
    private nint GetRidFunc;
    private void* ClassUserdata;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct GdExtensionInstanceBindingCallbacks
{
    private nint CreateCallback;
    private nint FreeCallback;
    private nint ReferenceCallback;
}