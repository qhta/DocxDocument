using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the set of properties for a group shape in a Wordprocessing document.
/// This class provides configuration for black and white rendering, group transformations, fill settings, visual effects, and 3D scene properties, enabling advanced layout and appearance control for grouped drawing elements.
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
[ChildOf(typeof(DMDO.GroupShape))]
[ChildOf(typeof(DMDO.GroupShapeType))]
[ChildOf(typeof(DMDO.ShapeTree))]
public abstract partial class GroupShapeProperties<T>: ModelElement<T> where T: DX.OpenXmlElement
{
  /// <summary>
  /// The black and white rendering mode for the group shape, specifying how it appears when displayed or printed in monochrome.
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
  /// The 2D transformation applied to the group, including translation, scaling, rotation, and skew for grouped objects.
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
  /// Fill settings for the group shape, specifying color, gradient, or pattern fills.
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
  /// List of visual effects applied to the group shape, such as shadows, glows, and reflections.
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
  /// Effect DAG (Directed Acyclic Graph) for advanced effect sequencing and layering on the group shape.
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
  /// 3D scene settings for the group shape, defining camera, lighting, and perspective.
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
  /// List of extensions for the group shape, allowing for additional properties and behaviors to be defined.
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

/// <summary>
/// Specific DXOD.GroupShapeProperties mapping type for Wordprocessing documents, providing concrete implementation of group shape properties with serialization and deserialization support.
/// </summary>
[OpenXmlType(typeof(DXOD.GroupShapeProperties))]
[DataContract]
[XmlRoot("GroupShapeProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMDO.GroupShape))]
[ChildOf(typeof(DMDO.GroupShapeType))]
[ChildOf(typeof(DMDO.ShapeTree))]
public partial class GroupShapeProperties: GroupShapeProperties<DXOD.GroupShapeProperties>
{

}