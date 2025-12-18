using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpExtensionExample.GodotExtensionApi;

namespace CSharpExtensionExample;

public unsafe struct AotExample
{
    private static readonly GdExtensionInstanceBindingCallbacks BindingCallbacks;

    private GdExtensionObjectPtr ObjectPtr;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static GdExtensionObjectPtr CreateInstance(void* pClassUserdata)
    {
        using StringName controlName = "Control";
        using StringName exampleName = "AotExample";
        var control = GdExtensionClassDb.ConstructObject(&controlName);

        var self = (AotExample*)GdExtensionCore.MemAlloc(sizeof(AotExample));
        self->ObjectPtr = control;

        GdExtensionCore.ObjectSetInstance(control, &exampleName, self);
        fixed (GdExtensionInstanceBindingCallbacks* pCallbacks = &BindingCallbacks)
        {
            GdExtensionCore.ObjectSetInstanceBinding(control, ExtensionEntry.ClassLibrary, self, pCallbacks);
        }

        return control;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static void FreeInstance(void* pClassUserdata, GdExtensionClassInstancePtr pInstance)
    {
        if (pInstance.IsNull())
        {
            return;
        }

        GdExtensionCore.MemFree(pInstance);
    }
}