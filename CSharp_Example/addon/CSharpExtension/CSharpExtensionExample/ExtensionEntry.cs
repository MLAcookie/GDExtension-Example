using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpExtensionExample.GodotExtensionApi;
using unsafe GdExtensionInterfaceGetProcAddressPtr =
    delegate* unmanaged[Cdecl]<byte*, delegate* unmanaged[Cdecl]<void>>;

namespace CSharpExtensionExample;

public unsafe class ExtensionEntry
{
    public static GdExtensionClassLibraryPtr ClassLibrary;

    [UnmanagedCallersOnly(EntryPoint = "aot_init")]
    public static GdExtensionBool Init(
        GdExtensionInterfaceGetProcAddressPtr pGetProcAddress,
        void* pLibrary,
        GdExtensionInitialization* rInitialization)
    {
        ClassLibrary = pLibrary;
        Console.WriteLine("Test from CSharp AotTest");
        LoadApi(pGetProcAddress);

        var version2 = new GdExtensionGodotVersion2();
        GdExtensionCore.GetGodotVersion2(&version2);
        Console.WriteLine($"Godot Version: {version2.String}");
        Console.WriteLine("===== Test Done =====");

        delegate* unmanaged[Cdecl]<void*, GdExtensionInitializationLevel, void> initPtr = &InitializeModule;
        rInitialization->Initialize = initPtr;
        delegate* unmanaged[Cdecl]<void*, GdExtensionInitializationLevel, void> deinitPtr = &DeinitializeModule;
        rInitialization->Deinitialize = deinitPtr;
        rInitialization->Userdata = null;
        rInitialization->MinimumInitializationLevel = GdExtensionInitializationLevel.Scene;
        return true;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void InitializeModule(void* pUserdata, GdExtensionInitializationLevel level)
    {
        if (level != GdExtensionInitializationLevel.Scene)
        {
            return;
        }

        using StringName className = "AotExample";
        using StringName parentClassName = "Control";
        delegate* unmanaged[Cdecl]<void*, GdExtensionObjectPtr> createInstancePtr = &AotExample.CreateInstance;
        delegate* unmanaged[Cdecl]<void*, GdExtensionClassInstancePtr, void> freeInstancePtr =
            &AotExample.FreeInstance;
        GdExtensionClassCreationInfo2 classInfo = new()
        {
            IsVirtual = false,
            IsAbstract = false,
            IsExposed = true,
            CreateInstanceFunc = createInstancePtr,
            FreeInstanceFunc = freeInstancePtr,
        };
        GdExtensionClassDb.RegisterExtensionClass2(ClassLibrary, &className, &parentClassName, &classInfo);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void DeinitializeModule(void* pUserdata, GdExtensionInitializationLevel level)
    {
    }

    private static void LoadApi(GdExtensionInterfaceGetProcAddress pGetProcAddress)
    {
        delegate* unmanaged[Cdecl]<void> ptr;

        ptr = pGetProcAddress.Invoke("get_godot_version2");
        GdExtensionCore.GetGodotVersion2 = (delegate* unmanaged[Cdecl]<GdExtensionGodotVersion2*, void>)ptr;

        ptr = pGetProcAddress.Invoke("string_name_new_with_latin1_chars");
        StringName.ConstructPtr = (delegate* unmanaged[Cdecl]<StringName*, byte*, GdExtensionBool, void>)ptr;

        ptr = pGetProcAddress.Invoke("variant_get_ptr_destructor");
        GdExtensionCore.VariantGetPtrDestructor =
            (delegate* unmanaged[Cdecl]<GdExtensionVariantType, delegate* unmanaged[Cdecl]<void*, void>>)ptr;
        StringName.DestructPtr = GdExtensionCore.VariantGetPtrDestructor(GdExtensionVariantType.StringName);

        ptr = pGetProcAddress.Invoke("classdb_register_extension_class2");
        GdExtensionClassDb.RegisterExtensionClass2 =
            (delegate* unmanaged[Cdecl]<void*, StringName*, StringName*, GdExtensionClassCreationInfo2*, void>)ptr;

        ptr = pGetProcAddress.Invoke("classdb_construct_object");
        GdExtensionClassDb.ConstructObject = (delegate* unmanaged[Cdecl]<StringName*, GdExtensionObjectPtr>)ptr;

        ptr = pGetProcAddress.Invoke("mem_alloc");
        GdExtensionCore.MemAlloc = (delegate* unmanaged[Cdecl]<int, void*>)ptr;

        ptr = pGetProcAddress.Invoke("mem_free");
        GdExtensionCore.MemFree = (delegate* unmanaged[Cdecl]<void*, void>)ptr;

        ptr = pGetProcAddress.Invoke("object_set_instance");
        GdExtensionCore.ObjectSetInstance =
            (delegate* unmanaged[Cdecl]<GdExtensionObjectPtr, StringName*, GdExtensionClassInstancePtr, void>)ptr;

        ptr = pGetProcAddress.Invoke("object_set_instance_binding");
        GdExtensionCore.ObjectSetInstanceBinding =
            (delegate* unmanaged[Cdecl]<GdExtensionObjectPtr, void*, void*, GdExtensionInstanceBindingCallbacks*, void>)
            ptr;
    }
}