namespace DocumentModel.Drawings;

/// <summary>
///   Apply 3D shape properties.
/// </summary>
[OpenXmlType(typeof(DXD.Shape3DType))]
[DataContract]
[XmlRoot("Shape3DType", Namespace = "DocumentModel.Drawings")]
public partial class Shape3DType: ModelElement<DXD.Shape3DType>, IExtendableElement
{
  /// <summary>
  ///   Shape Depth
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.Z))]
  public Int64? Z
  {
    get => GetValueProperty<Int64>(ref _Z, GetBackstageElement()?.Z);
    set => UpdateField(ref _Z, value);
  }

  private Int64? _Z;

  /// <summary>
  ///   Extrusion Height
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtrusionHeight))]
  public Int64? ExtrusionHeight
  {
    get => GetValueProperty<Int64>(ref _ExtrusionHeight, GetBackstageElement()?.ExtrusionHeight);
    set => UpdateField(ref _ExtrusionHeight, value);
  }

  private Int64? _ExtrusionHeight;

  /// <summary>
  ///   Contour Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ContourWidth))]
  public Int64? ContourWidth
  {
    get => GetValueProperty<Int64>(ref _ContourWidth, GetBackstageElement()?.ContourWidth);
    set => UpdateField(ref _ContourWidth, value);
  }

  private Int64? _ContourWidth;

  /// <summary>
  ///   Preset Material Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.PresetMaterial))]
  public PresetMaterial? PresetMaterial
  {
    get => GetValueProperty<PresetMaterial>(ref _PresetMaterial, GetBackstageElement()?.PresetMaterial);
    set => UpdateField(ref _PresetMaterial, value);
  }

  private PresetMaterial? _PresetMaterial;

  /// <summary>
  ///   Top Bevel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.BevelTop))]
  public Bevel? BevelTop
  {
    get => GetProperty<Bevel>(ref _BevelTop, GetBackstageElement()?.BevelTop);
    set => UpdateField(ref _BevelTop, value);
  }

  private Bevel? _BevelTop;

  /// <summary>
  ///   Bottom Bevel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.BevelBottom))]
  public Bevel? BevelBottom
  {
    get => GetProperty<Bevel>(ref _BevelBottom, GetBackstageElement()?.BevelBottom);
    set => UpdateField(ref _BevelBottom, value);
  }

  private Bevel? _BevelBottom;

  /// <summary>
  ///   Extrusion Color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtrusionColor))]
  public ExtrusionColor? ExtrusionColor
  {
    get => GetProperty<ExtrusionColor>(ref _ExtrusionColor, GetBackstageElement()?.ExtrusionColor);
    set => UpdateField(ref _ExtrusionColor, value);
  }

  private ExtrusionColor? _ExtrusionColor;

  /// <summary>
  ///   Contour Color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ContourColor))]
  public ContourColor? ContourColor
  {
    get => GetProperty<ContourColor>(ref _ContourColor, GetBackstageElement()?.ContourColor);
    set => UpdateField(ref _ContourColor, value);
  }

  private ContourColor? _ContourColor;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private ExtensionList? _ExtensionList;
}