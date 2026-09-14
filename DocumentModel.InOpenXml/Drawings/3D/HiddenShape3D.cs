namespace DocumentModel.Drawings;

/// <summary>
///   Represents hidden 3D shape properties, including depth, extrusion, contour, material, bevels, and color settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ContourColor</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.ExtrusionColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10D.HiddenShape3D))]
[DataContract]
[XmlRoot("HiddenShape3D", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(ShapePropertiesExtension))]
public partial class HiddenShape3D: ModelElement<DXO10D.HiddenShape3D>
{
  /// <summary>
  ///   Shape depth along the Z-axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.Z))]
  public Int64? Z
  {
    get => GetProperty<Int64>(ref _Z, GetBackstageObject()?.Z);
    set => SetProperty(ref _Z, value);
  }
  private Int64? _Z;

  /// <summary>
  ///   Height of the extrusion applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ExtrusionHeight))]
  public Int64? ExtrusionHeight
  {
    get => GetProperty<Int64>(ref _ExtrusionHeight, GetBackstageObject()?.ExtrusionHeight);
    set => SetProperty(ref _ExtrusionHeight, value);
  }
  private Int64? _ExtrusionHeight;

  /// <summary>
  ///   Width of the contour around the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ContourWidth))]
  public Int64? ContourWidth
  {
    get => GetProperty<Int64>(ref _ContourWidth, GetBackstageObject()?.ContourWidth);
    set => SetProperty(ref _ContourWidth, value);
  }
  private Int64? _ContourWidth;

  /// <summary>
  ///   Preset material type applied to the shape's surface.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.PresetMaterial))]
  public PresetMaterial? PresetMaterial
  {
    get => GetProperty<PresetMaterial>(ref _PresetMaterial, GetBackstageObject()?.PresetMaterial);
    set => SetProperty(ref _PresetMaterial, value);
  }
  private PresetMaterial? _PresetMaterial;

  /// <summary>
  ///   Top bevel effect applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.BevelTop))]
  public Bevel? BevelTop
  {
    get => GetProperty<Bevel>(ref _BevelTop, GetBackstageObject()?.BevelTop);
    set => SetProperty(ref _BevelTop, value);
  }
  private Bevel? _BevelTop;

  /// <summary>
  ///   Bottom bevel effect applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.BevelBottom))]
  public Bevel? BevelBottom
  {
    get => GetProperty<Bevel>(ref _BevelBottom, GetBackstageObject()?.BevelBottom);
    set => SetProperty(ref _BevelBottom, value);
  }
  private Bevel? _BevelBottom;

  /// <summary>
  ///   Color used for the extrusion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ExtrusionColor))]
  public ExtrusionColor? ExtrusionColor
  {
    get => GetProperty<ExtrusionColor>(ref _ExtrusionColor, GetBackstageObject()?.ExtrusionColor);
    set => SetProperty(ref _ExtrusionColor, value);
  }
  private ExtrusionColor? _ExtrusionColor;

  /// <summary>
  ///   Color used for the contour.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ContourColor))]
  public ContourColor? ContourColor
  {
    get => GetProperty<ContourColor>(ref _ContourColor, GetBackstageObject()?.ContourColor);
    set => SetProperty(ref _ContourColor, value);
  }
  private ContourColor? _ContourColor;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenShape3D.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
