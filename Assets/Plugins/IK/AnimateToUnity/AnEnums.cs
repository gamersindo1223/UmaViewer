// AnimateToUnity (An2U) enums — faithful port from dump_windows.cs (TypeDefIndex 42676..42705).
// All il2cpp enums are int32-backed; declaration order = ordinal (the dump shows no explicit literals).
// For AssetBundle typetree binding an enum field serializes as a 4-byte int, so these back the An* parameter fields.
namespace AnimateToUnity
{
    public enum AnObjectTypes { Motion, Object, Plane, Text, Mask, AlphaMask, StencilMask, StencilAlphaMask, Opaque, ObjectMask, ObjectAlphaMask }
    public enum AnObjectControlInfoTypes { None, MotionPlayByLabel, MotionPlayByTime }
    public enum AnBlendModeTypes { Normal, Add, Sub, Multiply, HardLight, Invert }
    public enum AnShaderTypes
    {
        Normal, Add, Sub, Multiply, HardLight, Invert, Opaque, Mask, AlphaMask, AlphaMaskMultiply, Grayscale,
        StencilMask, StencilAlphaMask, ObjectMask, ObjectAlphaMask, Normal3D, Add3D, NormalBlur, AddBlur,
        MultiplyBlur, GrayscaleBlur, NormalHorizontalFade, NormalVerticalFade, NormalGradation, AddGradation,
        MultiplyGradation, GrayscaleGradation
    }
    public enum AnPlaceAnchorTypes { Default, TopLeft, TopCenter, TopRight, MiddleLeft, MiddleCenter, MiddleRight, BottomLeft, BottomCenter, BottomRight }
    public enum AnPlaceAnchorScaleTypes { Default, Fix }
    public enum AnPlaceAnchorAttachTypes { Default, Edge, Margin }
    public enum AnScreenCastTypes { OthographicCamera, ExpandBaseCanvas, ShrinkBaseCanvas, WidthBaseCanvas, HeightBaseCanvas, ConstantPixelCanvas, Raw }
    public enum AnCollisionTypes { None, Square, Circle, Square2D, Circle2D }
    public enum AnTransformAnimationFlags
    {
        Position, PositionX, PositionY, PositionZ, PositionOffset, PositionOffsetX, PositionOffsetY, PositionOffsetZ,
        Rotate, RotateX, RotateY, RotateZ, Scale, ScaleX, ScaleY, ScaleZ, Shear, ShearX, ShearY
    }
    public enum AnColorAnimationFlags { Color, ColorR, ColorG, ColorB, ColorA, ColorOffset, ColorOffsetR, ColorOffsetG, ColorOffsetB, ColorOffsetA }
    public enum AnBlurAnimationFlags { Blur, BlurX, BlurY }
    public enum AnTimeModeTypes { Normal, Sync }
    public enum AnUVValueTypes { Repeat, Offset, Animation }
    public enum AnTextMeshTypes { Normal, Shadow, Outline, ShadowAndOutline }
    public enum AnPlaneTypes { Normal, NineSlice, FullNineSlice }
    public enum AnMeshTypes { Normal, NineSlice, Mesh, Model }
    public enum AnTextMeshFlags { Normal, Shadow, Outline }
    public enum AnTextTargetTypes { NormalText, RichText, IconText }
    public enum AnMotionActionTypes { Start, Loop, End }
    public enum AnTextureTypes { None, ColorAndAlpha, ColorOnly }
    public enum AnMaterialTypes { GlobalShared, LocalShared, NotShared }
    public enum AnUITypes { None, Button, CheckButton, ImageNumber, ProgressBar, ScrollBar, SlideBar, CheckButtonList, TextScroll, ObjectScroll, ObjectScrollList, UpDownArrow }
    public enum AnPrimitiveMeshTypes { None, Sphere, Cube, Ring, Cylinder, Plane }
    public enum AnTextureCombinationTypes { None, ColorRGB_And_AlphaR, ColorRGB_And_AlphaA, ColorRGBA }
    public enum AnColorTextureFormatTypes { Compress, RGB16Bit, RGB24Bit, None }
    public enum AnAlphaTextureFormatTypes { Compress, A8Bit, None }
    public enum AnStencilCompareFuncTypes { None, Disabled, Never, Less, Equal, LessEqual, Greater, NotEqual, GreaterEqual, Always }
    public enum AnFillType { None, Horizontal, Vertical, Radial }
}

// Global-namespace enums (the dump declares these WITHOUT the AnimateToUnity prefix — used by AnObjectParameter/AnMotion).
public enum ResetModeTypes { ResetAll, None, ResetLabel }
public enum StateTypes { Playing, Pause }
