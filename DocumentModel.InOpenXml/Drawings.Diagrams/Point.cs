namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Point.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.PropertySet</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.PtExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.TextBody</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.Point))]
[DataContract]
[XmlRoot("Point", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(PointList))]
public partial class Point: ModelElement<DXDD.Point>
{
  /// <summary>
  ///   Model Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.ModelId))]
  public string? ModelId
  {
    get => GetProperty(ref _ModelId, GetBackstageObject()?.ModelId);
    set => SetProperty(ref _ModelId, value);
  }
  private string? _ModelId;

  /// <summary>
  ///   Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.Type))]
  public Point? Type
  {
    get => GetProperty<Point>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private Point? _Type;

  /// <summary>
  ///   Connection Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.ConnectionId))]
  public string? ConnectionId
  {
    get => GetProperty(ref _ConnectionId, GetBackstageObject()?.ConnectionId);
    set => SetProperty(ref _ConnectionId, value);
  }
  private string? _ConnectionId;

  /// <summary>
  ///   Property Set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.PropertySet))]
  public PropertySet? PropertySet
  {
    get => GetProperty<PropertySet>(ref _PropertySet, GetBackstageObject()?.PropertySet);
    set => SetProperty(ref _PropertySet, value);
  }
  private PropertySet? _PropertySet;

  /// <summary>
  ///   Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Text Body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.TextBody))]
  public TextBody? TextBody
  {
    get => GetProperty<TextBody>(ref _TextBody, GetBackstageObject()?.TextBody);
    set => SetProperty(ref _TextBody, value);
  }
  private TextBody? _TextBody;

  /// <summary>
  ///   PtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.PtExtensionList))]
  public PtExtensionList? PtExtensionList
  {
    get => GetProperty<PtExtensionList>(ref _PtExtensionList, GetBackstageObject()?.PtExtensionList);
    set => SetProperty(ref _PtExtensionList, value);
  }
  private PtExtensionList? _PtExtensionList;
}
