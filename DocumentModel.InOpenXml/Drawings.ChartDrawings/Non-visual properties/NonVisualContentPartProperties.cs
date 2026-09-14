namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NonVisualContentPartProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.NonVisualDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.NonVisualInkContentPartProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10DCD.NonVisualContentPartProperties))]
[DataContract]
[XmlRoot("NonVisualContentPartProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ContentPart))]
public partial class NonVisualContentPartProperties: ModelElement<DXO10DCD.NonVisualContentPartProperties>
{
  /// <summary>
  /// Specifies the non visual drawing properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualContentPartProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Specifies the non visual ink content part properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualContentPartProperties.NonVisualInkContentPartProperties))]
  public NonVisualInkContentPartProperties? NonVisualInkContentPartProperties
  {
    get => GetProperty<NonVisualInkContentPartProperties>(ref _NonVisualInkContentPartProperties, GetBackstageObject()?.NonVisualInkContentPartProperties);
    set => SetProperty(ref _NonVisualInkContentPartProperties, value);
  }
  private NonVisualInkContentPartProperties? _NonVisualInkContentPartProperties;
}
