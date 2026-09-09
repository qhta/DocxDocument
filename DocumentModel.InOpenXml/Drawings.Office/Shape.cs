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
    get => GetProperty(ref _ModelId, GetBackstageElement()?.ModelId);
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
    get => GetProperty<ShapeNonVisualProperties>(ref _ShapeNonVisualProperties, GetBackstageElement()?.ShapeNonVisualProperties);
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
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageElement()?.ShapeProperties);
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
    get => GetProperty<ShapeStyle>(ref _ShapeStyle, GetBackstageElement()?.ShapeStyle);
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
    get => GetProperty<TextBody>(ref _TextBody, GetBackstageElement()?.TextBody);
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
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageElement()?.Transform2D);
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
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageElement()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}