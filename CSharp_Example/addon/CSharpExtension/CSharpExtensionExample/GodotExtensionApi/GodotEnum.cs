namespace CSharpExtensionExample.GodotExtensionApi;

public enum GdExtensionInitializationLevel
{
    Core,
    Servers,
    Scene,
    Editor,
}

public enum GdExtensionVariantType
{
    Nil,

    // atomic
    Bool,
    Int,
    Float,
    String,

    // math
    Vector2,
    Vector2I,
    Rect2,
    Rect2I,
    Vector3,
    Vector3I,
    Transform2D,
    Vector4,
    Vector4I,
    Plane,
    Quaternion,
    AaBb,
    Basis,
    Transform3D,
    Projection,

    // misc
    Color,
    StringName,
    NodePath,
    Rid,
    Object,
    Callable,
    Signal,
    Dictionary,
    Array,

    // array type
    PackedByteArray,
    PackedInt32Array,
    PackedInt64Array,
    PackedFloat32Array,
    PackedFloat64Array,
    PackedStringArray,
    PackedVector2Array,
    PackedVector3Array,
    PackedColorArray,
    PackedVector4Array,
}