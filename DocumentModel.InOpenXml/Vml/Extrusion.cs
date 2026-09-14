namespace DocumentModel.Vml;

/// <summary>
///   3D Extrusion.
/// </summary>
[OpenXmlType(typeof(DXVO.Extrusion))]
[DataContract]
[XmlRoot("Extrusion", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeDefaults))]
[ChildOf(typeof(ShapeType))]
public partial class Extrusion: ModelElement<DXVO.Extrusion>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Extrusion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.On))]
  public bool? On
  {
    get => GetProperty<bool>(ref _On, GetBackstageObject()?.On);
    set => SetProperty(ref _On, value);
  }
  private bool? _On;

  /// <summary>
  ///   Extrusion Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Type))]
  public ExtrusionType? Type
  {
    get => GetProperty<ExtrusionType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private ExtrusionType? _Type;

  /// <summary>
  ///   Extrusion Render Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Render))]
  public ExtrusionRender? Render
  {
    get => GetProperty<ExtrusionRender>(ref _Render, GetBackstageObject()?.Render);
    set => SetProperty(ref _Render, value);
  }
  private ExtrusionRender? _Render;

  /// <summary>
  ///   Extrusion Viewpoint Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.ViewpointOrigin))]
  public string? ViewpointOrigin
  {
    get => GetProperty(ref _ViewpointOrigin, GetBackstageObject()?.ViewpointOrigin);
    set => SetProperty(ref _ViewpointOrigin, value);
  }
  private string? _ViewpointOrigin;

  /// <summary>
  ///   Extrusion Viewpoint
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Viewpoint))]
  public string? Viewpoint
  {
    get => GetProperty(ref _Viewpoint, GetBackstageObject()?.Viewpoint);
    set => SetProperty(ref _Viewpoint, value);
  }
  private string? _Viewpoint;

  /// <summary>
  ///   Extrusion Skew Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.SkewAngle))]
  public Single? SkewAngle
  {
    get => GetProperty<Single>(ref _SkewAngle, GetBackstageObject()?.SkewAngle);
    set => SetProperty(ref _SkewAngle, value);
  }
  private Single? _SkewAngle;

  /// <summary>
  ///   Extrusion Skew
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.SkewAmount))]
  public string? SkewAmount
  {
    get => GetProperty(ref _SkewAmount, GetBackstageObject()?.SkewAmount);
    set => SetProperty(ref _SkewAmount, value);
  }
  private string? _SkewAmount;

  /// <summary>
  ///   Forward Extrusion
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.ForceDepth))]
  public string? ForceDepth
  {
    get => GetProperty(ref _ForceDepth, GetBackstageObject()?.ForceDepth);
    set => SetProperty(ref _ForceDepth, value);
  }
  private string? _ForceDepth;

  /// <summary>
  ///   Backward Extrusion Depth
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.BackDepth))]
  public string? BackDepth
  {
    get => GetProperty(ref _BackDepth, GetBackstageObject()?.BackDepth);
    set => SetProperty(ref _BackDepth, value);
  }
  private string? _BackDepth;

  /// <summary>
  ///   Rotation Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Orientation))]
  public string? Orientation
  {
    get => GetProperty(ref _Orientation, GetBackstageObject()?.Orientation);
    set => SetProperty(ref _Orientation, value);
  }
  private string? _Orientation;

  /// <summary>
  ///   Rotation Around Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.OrientationAngle))]
  public Single? OrientationAngle
  {
    get => GetProperty<Single>(ref _OrientationAngle, GetBackstageObject()?.OrientationAngle);
    set => SetProperty(ref _OrientationAngle, value);
  }
  private Single? _OrientationAngle;

  /// <summary>
  ///   Rotation Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LockRotationCenter))]
  public bool? LockRotationCenter
  {
    get => GetProperty<bool>(ref _LockRotationCenter, GetBackstageObject()?.LockRotationCenter);
    set => SetProperty(ref _LockRotationCenter, value);
  }
  private bool? _LockRotationCenter;

  /// <summary>
  ///   Center of Rotation Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.AutoRotationCenter))]
  public bool? AutoRotationCenter
  {
    get => GetProperty<bool>(ref _AutoRotationCenter, GetBackstageObject()?.AutoRotationCenter);
    set => SetProperty(ref _AutoRotationCenter, value);
  }
  private bool? _AutoRotationCenter;

  /// <summary>
  ///   Rotation Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.RotationCenter))]
  public string? RotationCenter
  {
    get => GetProperty(ref _RotationCenter, GetBackstageObject()?.RotationCenter);
    set => SetProperty(ref _RotationCenter, value);
  }
  private string? _RotationCenter;

  /// <summary>
  ///   X-Y Rotation Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.RotationAngle))]
  public string? RotationAngle
  {
    get => GetProperty(ref _RotationAngle, GetBackstageObject()?.RotationAngle);
    set => SetProperty(ref _RotationAngle, value);
  }
  private string? _RotationAngle;

  /// <summary>
  ///   Extrusion Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Color))]
  public VmlColor? Color
  {
    get => GetProperty<VmlColor>(ref _Color, GetBackstageObject()?.Color);
    set => SetProperty(ref _Color, value);
  }
  private VmlColor? _Color;

  /// <summary>
  ///   Shininess
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Shininess))]
  public Single? Shininess
  {
    get => GetProperty<Single>(ref _Shininess, GetBackstageObject()?.Shininess);
    set => SetProperty(ref _Shininess, value);
  }
  private Single? _Shininess;

  /// <summary>
  ///   Specularity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Specularity))]
  public VmlColor? Specularity
  {
    get => GetProperty<VmlColor>(ref _Specularity, GetBackstageObject()?.Specularity);
    set => SetProperty(ref _Specularity, value);
  }
  private VmlColor? _Specularity;

  /// <summary>
  ///   Diffuse Reflection
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Diffusity))]
  public string? Diffusity
  {
    get => GetProperty(ref _Diffusity, GetBackstageObject()?.Diffusity);
    set => SetProperty(ref _Diffusity, value);
  }
  private string? _Diffusity;

  /// <summary>
  ///   Metallic Surface Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Metal))]
  public bool? Metal
  {
    get => GetProperty<bool>(ref _Metal, GetBackstageObject()?.Metal);
    set => SetProperty(ref _Metal, value);
  }
  private bool? _Metal;

  /// <summary>
  ///   Simulated Bevel
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Edge))]
  public string? Edge
  {
    get => GetProperty(ref _Edge, GetBackstageObject()?.Edge);
    set => SetProperty(ref _Edge, value);
  }
  private string? _Edge;

  /// <summary>
  ///   Faceting Quality
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Facet))]
  public string? Facet
  {
    get => GetProperty(ref _Facet, GetBackstageObject()?.Facet);
    set => SetProperty(ref _Facet, value);
  }
  private string? _Facet;

  /// <summary>
  ///   Shape Face Lighting Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightFace))]
  public bool? LightFace
  {
    get => GetProperty<bool>(ref _LightFace, GetBackstageObject()?.LightFace);
    set => SetProperty(ref _LightFace, value);
  }
  private bool? _LightFace;

  /// <summary>
  ///   Brightness
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Brightness))]
  public string? Brightness
  {
    get => GetProperty(ref _Brightness, GetBackstageObject()?.Brightness);
    set => SetProperty(ref _Brightness, value);
  }
  private string? _Brightness;

  /// <summary>
  ///   Primary Light Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightPosition))]
  public string? LightPosition
  {
    get => GetProperty(ref _LightPosition, GetBackstageObject()?.LightPosition);
    set => SetProperty(ref _LightPosition, value);
  }
  private string? _LightPosition;

  /// <summary>
  ///   Primary Light Intensity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightLevel))]
  public string? LightLevel
  {
    get => GetProperty(ref _LightLevel, GetBackstageObject()?.LightLevel);
    set => SetProperty(ref _LightLevel, value);
  }
  private string? _LightLevel;

  /// <summary>
  ///   Primary Light Harshness Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightHarsh))]
  public bool? LightHarsh
  {
    get => GetProperty<bool>(ref _LightHarsh, GetBackstageObject()?.LightHarsh);
    set => SetProperty(ref _LightHarsh, value);
  }
  private bool? _LightHarsh;

  /// <summary>
  ///   Secondary Light Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightPosition2))]
  public string? LightPosition2
  {
    get => GetProperty(ref _LightPosition2, GetBackstageObject()?.LightPosition2);
    set => SetProperty(ref _LightPosition2, value);
  }
  private string? _LightPosition2;

  /// <summary>
  ///   Secondary Light Intensity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightLevel2))]
  public string? LightLevel2
  {
    get => GetProperty(ref _LightLevel2, GetBackstageObject()?.LightLevel2);
    set => SetProperty(ref _LightLevel2, value);
  }
  private string? _LightLevel2;

  /// <summary>
  ///   Secondary Light Harshness Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightHarsh2))]
  public bool? LightHarsh2
  {
    get => GetProperty<bool>(ref _LightHarsh2, GetBackstageObject()?.LightHarsh2);
    set => SetProperty(ref _LightHarsh2, value);
  }
  private bool? _LightHarsh2;
}