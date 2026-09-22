namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the GroupShapeProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.GroupFill</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.Scene3DType</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// <item><description>DocumentModel.Drawings.TransformGroup</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.GroupShapeProperties))]
[DataContract]
[XmlRoot("GroupShapeProperties", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(GroupShape))]
[ChildOf(typeof(GroupShapeType))]
[ChildOf(typeof(ShapeTree))]
public partial class GroupShapeProperties: ModelElement<DXOD.GroupShapeProperties>
{
  /// <summary>
  ///   Specifies the black and white mode for the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShapeProperties.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty(ref _BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   Represents the 2D transformation for grouped objects.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShapeProperties.TransformGroup))]
  public TransformGroup? TransformGroup
  {
    get => GetProperty(ref _TransformGroup);
    set => SetProperty(ref _TransformGroup, value);
  }
  private TransformGroup? _TransformGroup;

  /// <summary>
  ///   Represents the fill properties for the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetProperty(ref _Fill);
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   Represents the list of effects applied to the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetProperty(ref _EffectList);
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  ///   Represents the effect DAG (Directed Acyclic Graph) for the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetProperty(ref _EffectDag);
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;

  /// <summary>
  ///   Represents the 3D scene properties for the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetProperty(ref _Scene3DType);
    set => SetProperty(ref _Scene3DType, value);
  }
  private Scene3DType? _Scene3DType;

  /// <summary>
  ///   Represents the extension list for the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}

