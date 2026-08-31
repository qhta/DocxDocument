namespace DocumentModel.Drawings;

/// <summary>
///   Represents hidden 3D shape properties, including depth, extrusion, contour, material, bevels, and color settings.
/// </summary>
[OpenXmlType(typeof(DXO10D.HiddenShape3D))]
[DataContract]
[XmlRoot("HiddenShape3D", Namespace = "DocumentModel.Drawings")]
public partial class HiddenShape3D: ModelElement<DXO10D.HiddenShape3D>, IExtendableElement
{
  /// <summary>
  ///   Shape depth along the Z-axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.Z))]
  public Int64? Z
  {
    get => _Z ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.Z);
    set => UpdateField(ref _Z, value, nameof(Z));
  }
  private Int64? _Z;

  /// <summary>
  ///   Height of the extrusion applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ExtrusionHeight))]
  public Int64? ExtrusionHeight
  {
    get => _ExtrusionHeight ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.ExtrusionHeight);
    set => UpdateField(ref _ExtrusionHeight, value, nameof(ExtrusionHeight));
  }
  private Int64? _ExtrusionHeight;

  /// <summary>
  ///   Width of the contour around the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ContourWidth))]
  public Int64? ContourWidth
  {
    get => _ContourWidth ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.ContourWidth);
    set => UpdateField(ref _ContourWidth, value, nameof(ContourWidth));
  }
  private Int64? _ContourWidth;

  /// <summary>
  ///   Preset material type applied to the shape's surface.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.PresetMaterial))]
  public PresetMaterial? PresetMaterial
  {
    get => _PresetMaterial ??= (PresetMaterial?)GetProperty<PresetMaterial?>(GetBackstageElement()?.PresetMaterial);
    set => UpdateField(ref _PresetMaterial, value, nameof(PresetMaterial));
  }
  private PresetMaterial? _PresetMaterial;

  /// <summary>
  ///   Top bevel effect applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.BevelTop))]
  public Bevel? BevelTop
  {
    get => _BevelTop ??= (Bevel?)GetProperty<Bevel?>(GetBackstageElement()?.BevelTop);
    set => UpdateField(ref _BevelTop, value, nameof(BevelTop));
  }
  private Bevel? _BevelTop;

  /// <summary>
  ///   Bottom bevel effect applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.BevelBottom))]
  public Bevel? BevelBottom
  {
    get => _BevelBottom ??= (Bevel?)GetProperty<Bevel?>(GetBackstageElement()?.BevelBottom);
    set => UpdateField(ref _BevelBottom, value, nameof(BevelBottom));
  }
  private Bevel? _BevelBottom;

  /// <summary>
  ///   Color used for the extrusion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ExtrusionColor))]
  public ExtrusionColor? ExtrusionColor
  {
    get => _ExtrusionColor ??= (ExtrusionColor?)GetProperty<ExtrusionColor?>(GetBackstageElement()?.ExtrusionColor);
    set => UpdateField(ref _ExtrusionColor, value, nameof(ExtrusionColor));
  }
  private ExtrusionColor? _ExtrusionColor;

  /// <summary>
  ///   Color used for the contour.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ContourColor))]
  public ContourColor? ContourColor
  {
    get => _ContourColor ??= (ContourColor?)GetProperty<ContourColor?>(GetBackstageElement()?.ContourColor);
    set => UpdateField(ref _ContourColor, value, nameof(ContourColor));
  }
  private ContourColor? _ContourColor;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (ExtensionList?)GetProperty<ExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }
  private ExtensionList? _ExtensionList;
}