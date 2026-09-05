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
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Extrusion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.On))]
  public bool? On
  {
    get => GetValueProperty<bool>(ref _On, GetBackstageElement()?.On);
    set => UpdateField(ref _On, value);
  }

  private bool? _On;

  /// <summary>
  ///   Extrusion Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Type))]
  public ExtrusionType? Type
  {
    get => GetValueProperty<ExtrusionType>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private ExtrusionType? _Type;

  /// <summary>
  ///   Extrusion Render Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Render))]
  public ExtrusionRender? Render
  {
    get => GetValueProperty<ExtrusionRender>(ref _Render, GetBackstageElement()?.Render);
    set => UpdateField(ref _Render, value);
  }

  private ExtrusionRender? _Render;

  /// <summary>
  ///   Extrusion Viewpoint Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.ViewpointOrigin))]
  public string? ViewpointOrigin
  {
    get => GetStringProperty(ref _ViewpointOrigin, GetBackstageElement()?.ViewpointOrigin);
    set => UpdateStringField(ref _ViewpointOrigin, value);
  }

  private string? _ViewpointOrigin;

  /// <summary>
  ///   Extrusion Viewpoint
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Viewpoint))]
  public string? Viewpoint
  {
    get => GetStringProperty(ref _Viewpoint, GetBackstageElement()?.Viewpoint);
    set => UpdateStringField(ref _Viewpoint, value);
  }

  private string? _Viewpoint;

  /// <summary>
  ///   Extrusion Skew Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.SkewAngle))]
  public Single? SkewAngle
  {
    get => GetValueProperty<Single>(ref _SkewAngle, GetBackstageElement()?.SkewAngle);
    set => UpdateField(ref _SkewAngle, value);
  }

  private Single? _SkewAngle;

  /// <summary>
  ///   Extrusion Skew
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.SkewAmount))]
  public string? SkewAmount
  {
    get => GetStringProperty(ref _SkewAmount, GetBackstageElement()?.SkewAmount);
    set => UpdateStringField(ref _SkewAmount, value);
  }

  private string? _SkewAmount;

  /// <summary>
  ///   Forward Extrusion
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.ForceDepth))]
  public string? ForceDepth
  {
    get => GetStringProperty(ref _ForceDepth, GetBackstageElement()?.ForceDepth);
    set => UpdateStringField(ref _ForceDepth, value);
  }

  private string? _ForceDepth;

  /// <summary>
  ///   Backward Extrusion Depth
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.BackDepth))]
  public string? BackDepth
  {
    get => GetStringProperty(ref _BackDepth, GetBackstageElement()?.BackDepth);
    set => UpdateStringField(ref _BackDepth, value);
  }

  private string? _BackDepth;

  /// <summary>
  ///   Rotation Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Orientation))]
  public string? Orientation
  {
    get => GetStringProperty(ref _Orientation, GetBackstageElement()?.Orientation);
    set => UpdateStringField(ref _Orientation, value);
  }

  private string? _Orientation;

  /// <summary>
  ///   Rotation Around Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.OrientationAngle))]
  public Single? OrientationAngle
  {
    get => GetValueProperty<Single>(ref _OrientationAngle, GetBackstageElement()?.OrientationAngle);
    set => UpdateField(ref _OrientationAngle, value);
  }

  private Single? _OrientationAngle;

  /// <summary>
  ///   Rotation Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LockRotationCenter))]
  public bool? LockRotationCenter
  {
    get => GetValueProperty<bool>(ref _LockRotationCenter, GetBackstageElement()?.LockRotationCenter);
    set => UpdateField(ref _LockRotationCenter, value);
  }

  private bool? _LockRotationCenter;

  /// <summary>
  ///   Center of Rotation Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.AutoRotationCenter))]
  public bool? AutoRotationCenter
  {
    get => GetValueProperty<bool>(ref _AutoRotationCenter, GetBackstageElement()?.AutoRotationCenter);
    set => UpdateField(ref _AutoRotationCenter, value);
  }

  private bool? _AutoRotationCenter;

  /// <summary>
  ///   Rotation Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.RotationCenter))]
  public string? RotationCenter
  {
    get => GetStringProperty(ref _RotationCenter, GetBackstageElement()?.RotationCenter);
    set => UpdateStringField(ref _RotationCenter, value);
  }

  private string? _RotationCenter;

  /// <summary>
  ///   X-Y Rotation Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.RotationAngle))]
  public string? RotationAngle
  {
    get => GetStringProperty(ref _RotationAngle, GetBackstageElement()?.RotationAngle);
    set => UpdateStringField(ref _RotationAngle, value);
  }

  private string? _RotationAngle;

  /// <summary>
  ///   Extrusion Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Color))]
  public VmlColor? Color
  {
    get => GetProperty<VmlColor>(ref _Color, GetBackstageElement()?.Color);
    set => UpdateField(ref _Color, value);
  }

  private VmlColor? _Color;

  /// <summary>
  ///   Shininess
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Shininess))]
  public Single? Shininess
  {
    get => GetValueProperty<Single>(ref _Shininess, GetBackstageElement()?.Shininess);
    set => UpdateField(ref _Shininess, value);
  }

  private Single? _Shininess;

  /// <summary>
  ///   Specularity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Specularity))]
  public VmlColor? Specularity
  {
    get => GetProperty<VmlColor>(ref _Specularity, GetBackstageElement()?.Specularity);
    set => UpdateField(ref _Specularity, value);
  }

  private VmlColor? _Specularity;

  /// <summary>
  ///   Diffuse Reflection
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Diffusity))]
  public string? Diffusity
  {
    get => GetStringProperty(ref _Diffusity, GetBackstageElement()?.Diffusity);
    set => UpdateStringField(ref _Diffusity, value);
  }

  private string? _Diffusity;

  /// <summary>
  ///   Metallic Surface Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Metal))]
  public bool? Metal
  {
    get => GetValueProperty<bool>(ref _Metal, GetBackstageElement()?.Metal);
    set => UpdateField(ref _Metal, value);
  }

  private bool? _Metal;

  /// <summary>
  ///   Simulated Bevel
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Edge))]
  public string? Edge
  {
    get => GetStringProperty(ref _Edge, GetBackstageElement()?.Edge);
    set => UpdateStringField(ref _Edge, value);
  }

  private string? _Edge;

  /// <summary>
  ///   Faceting Quality
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Facet))]
  public string? Facet
  {
    get => GetStringProperty(ref _Facet, GetBackstageElement()?.Facet);
    set => UpdateStringField(ref _Facet, value);
  }

  private string? _Facet;

  /// <summary>
  ///   Shape Face Lighting Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightFace))]
  public bool? LightFace
  {
    get => GetValueProperty<bool>(ref _LightFace, GetBackstageElement()?.LightFace);
    set => UpdateField(ref _LightFace, value);
  }

  private bool? _LightFace;

  /// <summary>
  ///   Brightness
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.Brightness))]
  public string? Brightness
  {
    get => GetStringProperty(ref _Brightness, GetBackstageElement()?.Brightness);
    set => UpdateStringField(ref _Brightness, value);
  }

  private string? _Brightness;

  /// <summary>
  ///   Primary Light Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightPosition))]
  public string? LightPosition
  {
    get => GetStringProperty(ref _LightPosition, GetBackstageElement()?.LightPosition);
    set => UpdateStringField(ref _LightPosition, value);
  }

  private string? _LightPosition;

  /// <summary>
  ///   Primary Light Intensity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightLevel))]
  public string? LightLevel
  {
    get => GetStringProperty(ref _LightLevel, GetBackstageElement()?.LightLevel);
    set => UpdateStringField(ref _LightLevel, value);
  }

  private string? _LightLevel;

  /// <summary>
  ///   Primary Light Harshness Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightHarsh))]
  public bool? LightHarsh
  {
    get => GetValueProperty<bool>(ref _LightHarsh, GetBackstageElement()?.LightHarsh);
    set => UpdateField(ref _LightHarsh, value);
  }

  private bool? _LightHarsh;

  /// <summary>
  ///   Secondary Light Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightPosition2))]
  public string? LightPosition2
  {
    get => GetStringProperty(ref _LightPosition2, GetBackstageElement()?.LightPosition2);
    set => UpdateStringField(ref _LightPosition2, value);
  }

  private string? _LightPosition2;

  /// <summary>
  ///   Secondary Light Intensity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightLevel2))]
  public string? LightLevel2
  {
    get => GetStringProperty(ref _LightLevel2, GetBackstageElement()?.LightLevel2);
    set => UpdateStringField(ref _LightLevel2, value);
  }

  private string? _LightLevel2;

  /// <summary>
  ///   Secondary Light Harshness Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Extrusion.LightHarsh2))]
  public bool? LightHarsh2
  {
    get => GetValueProperty<bool>(ref _LightHarsh2, GetBackstageElement()?.LightHarsh2);
    set => UpdateField(ref _LightHarsh2, value);
  }

  private bool? _LightHarsh2;
}