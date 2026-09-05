namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Point.
/// </summary>
[OpenXmlType(typeof(DXDD.Point))]
[DataContract]
[XmlRoot("Point", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Point: ModelElement<DXDD.Point>
{
  /// <summary>
  ///   Model Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.ModelId))]
  public string? ModelId
  {
    get => GetStringProperty(ref _ModelId, GetBackstageElement()?.ModelId);
    set => UpdateStringField(ref _ModelId, value);
  }

  private string? _ModelId;

  /// <summary>
  ///   Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.Type))]
  public Point? Type
  {
    get => GetProperty<Point>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private Point? _Type;

  /// <summary>
  ///   Connection Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.ConnectionId))]
  public string? ConnectionId
  {
    get => GetStringProperty(ref _ConnectionId, GetBackstageElement()?.ConnectionId);
    set => UpdateStringField(ref _ConnectionId, value);
  }

  private string? _ConnectionId;

  /// <summary>
  ///   Property Set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.PropertySet))]
  public PropertySet? PropertySet
  {
    get => GetProperty<PropertySet>(ref _PropertySet, GetBackstageElement()?.PropertySet);
    set => UpdateField(ref _PropertySet, value);
  }

  private PropertySet? _PropertySet;

  /// <summary>
  ///   Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value);
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Text Body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.TextBody))]
  public TextBody? TextBody
  {
    get => GetProperty<TextBody>(ref _TextBody, GetBackstageElement()?.TextBody);
    set => UpdateField(ref _TextBody, value);
  }

  private TextBody? _TextBody;

  /// <summary>
  ///   PtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Point.PtExtensionList))]
  public PtExtensionList? PtExtensionList
  {
    get => GetProperty<PtExtensionList>(ref _PtExtensionList, GetBackstageElement()?.PtExtensionList);
    set => UpdateField(ref _PtExtensionList, value);
  }

  private PtExtensionList? _PtExtensionList;
}