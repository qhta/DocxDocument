namespace DocumentModel.Vml;

/// <summary>
///   3D Extrusion.
/// </summary>
[OpenXmlType(typeof(DXVO.Extrusion))]
[DataContract]
[XmlRoot("Extrusion", Namespace = "DocumentModel.Vml")]
public partial class Extrusion: ModelElement<DXVO.Extrusion>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => _Extension ??= (ExtensionHandlingBehavior?)GetProperty<ExtensionHandlingBehavior?>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Extrusion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.On))]
  public bool? On
  {
    get => _On ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value, nameof(On));
  }

  private bool? _On;

  /// <summary>
  ///   Extrusion Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Type))]
  public ExtrusionType? Type
  {
    get => _Type ??= (ExtrusionType?)GetProperty<ExtrusionType?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private ExtrusionType? _Type;

  /// <summary>
  ///   Extrusion Render Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Render))]
  public ExtrusionRender? Render
  {
    get => _Render ??= (ExtrusionRender?)GetProperty<ExtrusionRender?>(GetBackstageElement()?.Render);
    set => UpdateField(ref _Render, value, nameof(Render));
  }

  private ExtrusionRender? _Render;

  /// <summary>
  ///   Extrusion Viewpoint Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.ViewpointOrigin))]
  public string? ViewpointOrigin
  {
    get => _ViewpointOrigin ??= (string?)GetProperty<string?>(GetBackstageElement()?.ViewpointOrigin);
    set => UpdateField(ref _ViewpointOrigin, value, nameof(ViewpointOrigin));
  }

  private string? _ViewpointOrigin;

  /// <summary>
  ///   Extrusion Viewpoint
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Viewpoint))]
  public string? Viewpoint
  {
    get => _Viewpoint ??= (string?)GetProperty<string?>(GetBackstageElement()?.Viewpoint);
    set => UpdateField(ref _Viewpoint, value, nameof(Viewpoint));
  }

  private string? _Viewpoint;

  /// <summary>
  ///   Extrusion Skew Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.SkewAngle))]
  public Single? SkewAngle
  {
    get => _SkewAngle ??= (Single?)GetProperty<Single?>(GetBackstageElement()?.SkewAngle);
    set => UpdateField(ref _SkewAngle, value, nameof(SkewAngle));
  }

  private Single? _SkewAngle;

  /// <summary>
  ///   Extrusion Skew
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.SkewAmount))]
  public string? SkewAmount
  {
    get => _SkewAmount ??= (string?)GetProperty<string?>(GetBackstageElement()?.SkewAmount);
    set => UpdateField(ref _SkewAmount, value, nameof(SkewAmount));
  }

  private string? _SkewAmount;

  /// <summary>
  ///   Forward Extrusion
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.ForceDepth))]
  public string? ForceDepth
  {
    get => _ForceDepth ??= (string?)GetProperty<string?>(GetBackstageElement()?.ForceDepth);
    set => UpdateField(ref _ForceDepth, value, nameof(ForceDepth));
  }

  private string? _ForceDepth;

  /// <summary>
  ///   Backward Extrusion Depth
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.BackDepth))]
  public string? BackDepth
  {
    get => _BackDepth ??= (string?)GetProperty<string?>(GetBackstageElement()?.BackDepth);
    set => UpdateField(ref _BackDepth, value, nameof(BackDepth));
  }

  private string? _BackDepth;

  /// <summary>
  ///   Rotation Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Orientation))]
  public string? Orientation
  {
    get => _Orientation ??= (string?)GetProperty<string?>(GetBackstageElement()?.Orientation);
    set => UpdateField(ref _Orientation, value, nameof(Orientation));
  }

  private string? _Orientation;

  /// <summary>
  ///   Rotation Around Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.OrientationAngle))]
  public Single? OrientationAngle
  {
    get => _OrientationAngle ??= (Single?)GetProperty<Single?>(GetBackstageElement()?.OrientationAngle);
    set => UpdateField(ref _OrientationAngle, value, nameof(OrientationAngle));
  }

  private Single? _OrientationAngle;

  /// <summary>
  ///   Rotation Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LockRotationCenter))]
  public bool? LockRotationCenter
  {
    get => _LockRotationCenter ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.LockRotationCenter);
    set => UpdateField(ref _LockRotationCenter, value, nameof(LockRotationCenter));
  }

  private bool? _LockRotationCenter;

  /// <summary>
  ///   Center of Rotation Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.AutoRotationCenter))]
  public bool? AutoRotationCenter
  {
    get => _AutoRotationCenter ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AutoRotationCenter);
    set => UpdateField(ref _AutoRotationCenter, value, nameof(AutoRotationCenter));
  }

  private bool? _AutoRotationCenter;

  /// <summary>
  ///   Rotation Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.RotationCenter))]
  public string? RotationCenter
  {
    get => _RotationCenter ??= (string?)GetProperty<string?>(GetBackstageElement()?.RotationCenter);
    set => UpdateField(ref _RotationCenter, value, nameof(RotationCenter));
  }

  private string? _RotationCenter;

  /// <summary>
  ///   X-Y Rotation Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.RotationAngle))]
  public string? RotationAngle
  {
    get => _RotationAngle ??= (string?)GetProperty<string?>(GetBackstageElement()?.RotationAngle);
    set => UpdateField(ref _RotationAngle, value, nameof(RotationAngle));
  }

  private string? _RotationAngle;

  /// <summary>
  ///   Extrusion Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Color))]
  public VmlColor? Color
  {
    get => _Color ??= (VmlColor?)GetProperty<VmlColor?>(GetBackstageElement()?.Color);
    set => UpdateField(ref _Color, value, nameof(Color));
  }

  private VmlColor? _Color;

  /// <summary>
  ///   Shininess
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Shininess))]
  public Single? Shininess
  {
    get => _Shininess ??= (Single?)GetProperty<Single?>(GetBackstageElement()?.Shininess);
    set => UpdateField(ref _Shininess, value, nameof(Shininess));
  }

  private Single? _Shininess;

  /// <summary>
  ///   Specularity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Specularity))]
  public VmlColor? Specularity
  {
    get => _Specularity ??= (VmlColor?)GetProperty<VmlColor?>(GetBackstageElement()?.Specularity);
    set => UpdateField(ref _Specularity, value, nameof(Specularity));
  }

  private VmlColor? _Specularity;

  /// <summary>
  ///   Diffuse Reflection
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Diffusity))]
  public string? Diffusity
  {
    get => _Diffusity ??= (string?)GetProperty<string?>(GetBackstageElement()?.Diffusity);
    set => UpdateField(ref _Diffusity, value, nameof(Diffusity));
  }

  private string? _Diffusity;

  /// <summary>
  ///   Metallic Surface Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Metal))]
  public bool? Metal
  {
    get => _Metal ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Metal);
    set => UpdateField(ref _Metal, value, nameof(Metal));
  }

  private bool? _Metal;

  /// <summary>
  ///   Simulated Bevel
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Edge))]
  public string? Edge
  {
    get => _Edge ??= (string?)GetProperty<string?>(GetBackstageElement()?.Edge);
    set => UpdateField(ref _Edge, value, nameof(Edge));
  }

  private string? _Edge;

  /// <summary>
  ///   Faceting Quality
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Facet))]
  public string? Facet
  {
    get => _Facet ??= (string?)GetProperty<string?>(GetBackstageElement()?.Facet);
    set => UpdateField(ref _Facet, value, nameof(Facet));
  }

  private string? _Facet;

  /// <summary>
  ///   Shape Face Lighting Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightFace))]
  public bool? LightFace
  {
    get => _LightFace ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.LightFace);
    set => UpdateField(ref _LightFace, value, nameof(LightFace));
  }

  private bool? _LightFace;

  /// <summary>
  ///   Brightness
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Brightness))]
  public string? Brightness
  {
    get => _Brightness ??= (string?)GetProperty<string?>(GetBackstageElement()?.Brightness);
    set => UpdateField(ref _Brightness, value, nameof(Brightness));
  }

  private string? _Brightness;

  /// <summary>
  ///   Primary Light Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightPosition))]
  public string? LightPosition
  {
    get => _LightPosition ??= (string?)GetProperty<string?>(GetBackstageElement()?.LightPosition);
    set => UpdateField(ref _LightPosition, value, nameof(LightPosition));
  }

  private string? _LightPosition;

  /// <summary>
  ///   Primary Light Intensity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightLevel))]
  public string? LightLevel
  {
    get => _LightLevel ??= (string?)GetProperty<string?>(GetBackstageElement()?.LightLevel);
    set => UpdateField(ref _LightLevel, value, nameof(LightLevel));
  }

  private string? _LightLevel;

  /// <summary>
  ///   Primary Light Harshness Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightHarsh))]
  public bool? LightHarsh
  {
    get => _LightHarsh ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.LightHarsh);
    set => UpdateField(ref _LightHarsh, value, nameof(LightHarsh));
  }

  private bool? _LightHarsh;

  /// <summary>
  ///   Secondary Light Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightPosition2))]
  public string? LightPosition2
  {
    get => _LightPosition2 ??= (string?)GetProperty<string?>(GetBackstageElement()?.LightPosition2);
    set => UpdateField(ref _LightPosition2, value, nameof(LightPosition2));
  }

  private string? _LightPosition2;

  /// <summary>
  ///   Secondary Light Intensity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightLevel2))]
  public string? LightLevel2
  {
    get => _LightLevel2 ??= (string?)GetProperty<string?>(GetBackstageElement()?.LightLevel2);
    set => UpdateField(ref _LightLevel2, value, nameof(LightLevel2));
  }

  private string? _LightLevel2;

  /// <summary>
  ///   Secondary Light Harshness Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightHarsh2))]
  public bool? LightHarsh2
  {
    get => _LightHarsh2 ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.LightHarsh2);
    set => UpdateField(ref _LightHarsh2, value, nameof(LightHarsh2));
  }

  private bool? _LightHarsh2;
}