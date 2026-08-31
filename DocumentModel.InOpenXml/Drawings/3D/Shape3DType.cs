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
    get => _Z ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.Z);
    set => UpdateField(ref _Z, value, nameof(Z));
  }

  private Int64? _Z;

  /// <summary>
  ///   Extrusion Height
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtrusionHeight))]
  public Int64? ExtrusionHeight
  {
    get => _ExtrusionHeight ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.ExtrusionHeight);
    set => UpdateField(ref _ExtrusionHeight, value, nameof(ExtrusionHeight));
  }

  private Int64? _ExtrusionHeight;

  /// <summary>
  ///   Contour Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ContourWidth))]
  public Int64? ContourWidth
  {
    get => _ContourWidth ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.ContourWidth);
    set => UpdateField(ref _ContourWidth, value, nameof(ContourWidth));
  }

  private Int64? _ContourWidth;

  /// <summary>
  ///   Preset Material Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.PresetMaterial))]
  public PresetMaterial? PresetMaterial
  {
    get => _PresetMaterial ??= (PresetMaterial?)GetProperty<PresetMaterial?>(GetBackstageElement()?.PresetMaterial);
    set => UpdateField(ref _PresetMaterial, value, nameof(PresetMaterial));
  }

  private PresetMaterial? _PresetMaterial;

  /// <summary>
  ///   Top Bevel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.BevelTop))]
  public Bevel? BevelTop
  {
    get => _BevelTop ??= (Bevel?)GetProperty<Bevel?>(GetBackstageElement()?.BevelTop);
    set => UpdateField(ref _BevelTop, value, nameof(BevelTop));
  }

  private Bevel? _BevelTop;

  /// <summary>
  ///   Bottom Bevel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.BevelBottom))]
  public Bevel? BevelBottom
  {
    get => _BevelBottom ??= (Bevel?)GetProperty<Bevel?>(GetBackstageElement()?.BevelBottom);
    set => UpdateField(ref _BevelBottom, value, nameof(BevelBottom));
  }

  private Bevel? _BevelBottom;

  /// <summary>
  ///   Extrusion Color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtrusionColor))]
  public ExtrusionColor? ExtrusionColor
  {
    get => _ExtrusionColor ??= (ExtrusionColor?)GetProperty<ExtrusionColor?>(GetBackstageElement()?.ExtrusionColor);
    set => UpdateField(ref _ExtrusionColor, value, nameof(ExtrusionColor));
  }

  private ExtrusionColor? _ExtrusionColor;

  /// <summary>
  ///   Contour Color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Shape3DType.ContourColor))]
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
  [OpenXmlProperty(nameof(DXD.Shape3DType.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (ExtensionList?)GetProperty<ExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}