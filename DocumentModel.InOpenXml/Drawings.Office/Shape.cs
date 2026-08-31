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
    get => _ModelId ??= (string?)GetProperty<string?>(GetBackstageElement()?.ModelId);
    set => UpdateField(ref _ModelId, value, nameof(ModelId));
  }

  private string? _ModelId;

  /// <summary>
  ///   ShapeNonVisualProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Shape.ShapeNonVisualProperties))]
  public ShapeNonVisualProperties? ShapeNonVisualProperties
  {
    get => _ShapeNonVisualProperties ??=
      (ShapeNonVisualProperties?)GetProperty<ShapeNonVisualProperties?>(GetBackstageElement()?.ShapeNonVisualProperties);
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
    get => _ShapeProperties ??= (ShapeProperties?)GetProperty<ShapeProperties?>(GetBackstageElement()?.ShapeProperties);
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
    get => _ShapeStyle ??= (ShapeStyle?)GetProperty<ShapeStyle?>(GetBackstageElement()?.ShapeStyle);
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
    get => _TextBody ??= (TextBody?)GetProperty<TextBody?>(GetBackstageElement()?.TextBody);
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
    get => _Transform2D ??= (Transform2D?)GetProperty<Transform2D?>(GetBackstageElement()?.Transform2D);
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
    get => _OfficeArtExtensionList ??=
      (OfficeArtExtensionList?)GetProperty<OfficeArtExtensionList?>(GetBackstageElement()?.OfficeArtExtensionList);
    set => UpdateField(ref _OfficeArtExtensionList, value, nameof(OfficeArtExtensionList));
  }

  private OfficeArtExtensionList? _OfficeArtExtensionList;
}