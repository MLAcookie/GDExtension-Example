namespace CSharpExtensionExample.GodotExtensionApi;

public static unsafe class GdExtensionCore
{
    public static delegate* unmanaged[Cdecl]<int, void*> MemAlloc;
    public static delegate* unmanaged[Cdecl]<void*, void> MemFree;

    public static delegate* unmanaged[Cdecl]<GdExtensionObjectPtr, StringName*, GdExtensionClassInstancePtr, void>
        ObjectSetInstance;

    public static delegate*unmanaged[Cdecl]<GdExtensionObjectPtr, void*, void*, GdExtensionInstanceBindingCallbacks*,
        void>
        ObjectSetInstanceBinding;

    public static delegate* unmanaged[Cdecl]<GdExtensionGodotVersion2*, void>
        GetGodotVersion2;

    public static delegate* unmanaged[Cdecl]<GdExtensionVariantType,
        delegate* unmanaged[Cdecl]<void*, void>>
        VariantGetPtrDestructor;
}

public static unsafe class GdExtensionClassDb
{
    public static delegate* unmanaged[Cdecl]<void*,
        StringName*, StringName*,
        GdExtensionClassCreationInfo2*, void>
        RegisterExtensionClass2;

    public static delegate* unmanaged[Cdecl]<StringName*, GdExtensionObjectPtr>
        ConstructObject;
}