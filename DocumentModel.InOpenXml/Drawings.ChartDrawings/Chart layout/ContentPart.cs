namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents a content part embedded within a chart drawing that references external content through relationships.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ApplicationNonVisualDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.NonVisualContentPartProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.Transform2D</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10DCD.ContentPart))]
[DataContract]
[XmlRoot("ContentPart", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(DMD.ChartDrawing.AbsoluteAnchorSize))]
[ChildOf(typeof(DMD.ChartDrawing.GroupShape))]
[ChildOf(typeof(DMD.ChartDrawing.RelativeAnchorSize))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class ContentPart: ModelElement<DXO10DCD.ContentPart> //: OfficeArtExtendableElement
{
  /// <summary>
  /// Specifies the relationship id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.ContentPart.RelationshipId))]
  public string? RelationshipId
  {
    get => GetProperty(ref _RelationshipId, GetBackstageObject()?.RelationshipId);
    set => SetProperty(ref _RelationshipId, value);
  }
  private string? _RelationshipId;

  /// <summary>
  /// Specifies the black white mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.ContentPart.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackWhiteMode>(ref _BlackWhiteMode, GetBackstageObject()?.BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  /// Specifies the non visual content part properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.ContentPart.NonVisualContentPartProperties))]
  public NonVisualContentPartProperties? NonVisualContentPartProperties
  {
    get => GetProperty<NonVisualContentPartProperties>(ref _NonVisualContentPartProperties, GetBackstageObject()?.NonVisualContentPartProperties);
    set => SetProperty(ref _NonVisualContentPartProperties, value);
  }
  private NonVisualContentPartProperties? _NonVisualContentPartProperties;

  /// <summary>
  /// Specifies the application non visual drawing properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.ContentPart.ApplicationNonVisualDrawingProperties))]
  public ApplicationNonVisualDrawingProperties? ApplicationNonVisualDrawingProperties
  {
    get => GetProperty<ApplicationNonVisualDrawingProperties>(ref _ApplicationNonVisualDrawingProperties, GetBackstageObject()?.ApplicationNonVisualDrawingProperties);
    set => SetProperty(ref _ApplicationNonVisualDrawingProperties, value);
  }
  private ApplicationNonVisualDrawingProperties? _ApplicationNonVisualDrawingProperties;

  /// <summary>
  /// Specifies the transform2d.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.ContentPart.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Transform2D? _Transform2D;
}
