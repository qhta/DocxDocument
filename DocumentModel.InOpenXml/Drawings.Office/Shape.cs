namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the Shape Class.
/// </summary>
[OpenXmlType(typeof(DXOD.Shape))]
[DataContract]
[XmlRoot("Shape", Namespace = "DocumentModel.Drawings.Office")]
public partial class Shape: ModelElement<DXOD.Shape>
{
  /// <summary>
  ///   modelId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ModelId))]
  public string? ModelId
  {
    get => _ModelId ??= GetStringProperty(GetBackstageElement()?.ModelId);
    set => UpdateStringField(ref _ModelId, value, nameof(ModelId));
  }

  private string? _ModelId;

  /// <summary>
  ///   ShapeNonVisualProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ShapeNonVisualProperties))]
  public ShapeNonVisualProperties? ShapeNonVisualProperties
  {
    get => GetProperty<ShapeNonVisualProperties>(ref _ShapeNonVisualProperties, GetBackstageElement()?.ShapeNonVisualProperties);
    set => UpdateField(ref _ShapeNonVisualProperties, value, nameof(ShapeNonVisualProperties));
  }

  private ShapeNonVisualProperties? _ShapeNonVisualProperties;

  /// <summary>
  ///   ShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   ShapeStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => GetProperty<ShapeStyle>(ref _ShapeStyle, GetBackstageElement()?.ShapeStyle);
    set => UpdateField(ref _ShapeStyle, value, nameof(ShapeStyle));
  }

  private ShapeStyle? _ShapeStyle;

  /// <summary>
  ///   TextBody.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.TextBody))]
  public TextBody? TextBody
  {
    get => GetProperty<TextBody>(ref _TextBody, GetBackstageElement()?.TextBody);
    set => UpdateField(ref _TextBody, value, nameof(TextBody));
  }

  private TextBody? _TextBody;

  /// <summary>
  ///   Transform2D.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageElement()?.Transform2D);
    set => UpdateField(ref _Transform2D, value, nameof(Transform2D));
  }

  private Transform2D? _Transform2D;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageElement()?.OfficeArtExtensionList);
    set => UpdateField(ref _OfficeArtExtensionList, value, nameof(OfficeArtExtensionList));
  }

  private OfficeArtExtensionList? _OfficeArtExtensionList;
}