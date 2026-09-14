namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the Shape Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Office.ShapeNonVisualProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.ShapeStyle</description></item>
/// <item><description>DocumentModel.Drawings.Office.TextBody</description></item>
/// <item><description>DocumentModel.Drawings.Office.Transform2D</description></item>
/// <item><description>DocumentModel.OfficeArtExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.Shape))]
[DataContract]
[XmlRoot("Shape", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(GroupShape))]
[ChildOf(typeof(GroupShapeType))]
[ChildOf(typeof(ShapeTree))]
public partial class Shape: ModelElement<DXOD.Shape>
{
  /// <summary>
  ///   modelId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ModelId))]
  public string? ModelId
  {
    get => GetProperty(ref _ModelId, GetBackstageObject()?.ModelId);
    set => SetProperty(ref _ModelId, value);
  }
  private string? _ModelId;

  /// <summary>
  ///   ShapeNonVisualProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ShapeNonVisualProperties))]
  public ShapeNonVisualProperties? ShapeNonVisualProperties
  {
    get => GetProperty<ShapeNonVisualProperties>(ref _ShapeNonVisualProperties, GetBackstageObject()?.ShapeNonVisualProperties);
    set => SetProperty(ref _ShapeNonVisualProperties, value);
  }
  private ShapeNonVisualProperties? _ShapeNonVisualProperties;

  /// <summary>
  ///   ShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   ShapeStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => GetProperty<ShapeStyle>(ref _ShapeStyle, GetBackstageObject()?.ShapeStyle);
    set => SetProperty(ref _ShapeStyle, value);
  }
  private ShapeStyle? _ShapeStyle;

  /// <summary>
  ///   TextBody.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.TextBody))]
  public TextBody? TextBody
  {
    get => GetProperty<TextBody>(ref _TextBody, GetBackstageObject()?.TextBody);
    set => SetProperty(ref _TextBody, value);
  }
  private TextBody? _TextBody;

  /// <summary>
  ///   Transform2D.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Transform2D? _Transform2D;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
