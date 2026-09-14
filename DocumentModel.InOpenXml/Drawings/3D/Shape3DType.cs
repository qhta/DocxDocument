namespace DocumentModel.Drawings;

/// <summary>
///   Apply 3D shape properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ContourColor</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.ExtrusionColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Shape3DType))]
[DataContract]
[XmlRoot("Shape3DType", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BodyProperties))]
[ChildOf(typeof(DMD.ChartDrawing.ShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawings.ShapeProperties))]
[ChildOf(typeof(DMD.Charts.ChartShapeProperties))]
[ChildOf(typeof(DMD.Charts.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextBodyProperties))]
[ChildOf(typeof(DMD.Diagrams.ShapeProperties))]
[ChildOf(typeof(DMD.Diagrams.TextProperties))]
[ChildOf(typeof(EffectStyle))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(ShapeProperties))]
[ChildOf(typeof(DMWD.TextBodyProperties))]
public partial class Shape3DType: ModelElement<DXD.Shape3DType>
{
  /// <summary>
  ///   Shape Depth
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.Z))]
  public Int64? Z
  {
    get => GetProperty<Int64>(ref _Z, GetBackstageObject()?.Z);
    set => SetProperty(ref _Z, value);
  }
  private Int64? _Z;

  /// <summary>
  ///   Extrusion Height
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtrusionHeight))]
  public Int64? ExtrusionHeight
  {
    get => GetProperty<Int64>(ref _ExtrusionHeight, GetBackstageObject()?.ExtrusionHeight);
    set => SetProperty(ref _ExtrusionHeight, value);
  }
  private Int64? _ExtrusionHeight;

  /// <summary>
  ///   Contour Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ContourWidth))]
  public Int64? ContourWidth
  {
    get => GetProperty<Int64>(ref _ContourWidth, GetBackstageObject()?.ContourWidth);
    set => SetProperty(ref _ContourWidth, value);
  }
  private Int64? _ContourWidth;

  /// <summary>
  ///   Preset Material Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.PresetMaterial))]
  public PresetMaterial? PresetMaterial
  {
    get => GetProperty<PresetMaterial>(ref _PresetMaterial, GetBackstageObject()?.PresetMaterial);
    set => SetProperty(ref _PresetMaterial, value);
  }
  private PresetMaterial? _PresetMaterial;

  /// <summary>
  ///   Top Bevel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.BevelTop))]
  public Bevel? BevelTop
  {
    get => GetProperty<Bevel>(ref _BevelTop, GetBackstageObject()?.BevelTop);
    set => SetProperty(ref _BevelTop, value);
  }
  private Bevel? _BevelTop;

  /// <summary>
  ///   Bottom Bevel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.BevelBottom))]
  public Bevel? BevelBottom
  {
    get => GetProperty<Bevel>(ref _BevelBottom, GetBackstageObject()?.BevelBottom);
    set => SetProperty(ref _BevelBottom, value);
  }
  private Bevel? _BevelBottom;

  /// <summary>
  ///   Extrusion Color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtrusionColor))]
  public ExtrusionColor? ExtrusionColor
  {
    get => GetProperty<ExtrusionColor>(ref _ExtrusionColor, GetBackstageObject()?.ExtrusionColor);
    set => SetProperty(ref _ExtrusionColor, value);
  }
  private ExtrusionColor? _ExtrusionColor;

  /// <summary>
  ///   Contour Color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ContourColor))]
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
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
