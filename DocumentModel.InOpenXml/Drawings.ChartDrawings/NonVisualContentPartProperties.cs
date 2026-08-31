namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NonVisualContentPartProperties Class.
/// </summary>
[OpenXmlType(typeof(DXO10DCD.NonVisualContentPartProperties))]
[DataContract]
[XmlRoot("NonVisualContentPartProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class NonVisualContentPartProperties: ModelElement<DXO10DCD.NonVisualContentPartProperties>
{
  /// <summary>
  /// Specifies the non visual drawing properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualContentPartProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => _NonVisualDrawingProperties ??=
      (NonVisualDrawingProperties?)GetProperty<NonVisualDrawingProperties?>(GetBackstageElement()?.NonVisualDrawingProperties);
    set => UpdateField(ref _NonVisualDrawingProperties, value, nameof(NonVisualDrawingProperties));
  }

  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Specifies the non visual ink content part properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualContentPartProperties.NonVisualInkContentPartProperties))]
  public NonVisualInkContentPartProperties? NonVisualInkContentPartProperties
  {
    get => _NonVisualInkContentPartProperties ??=
      (NonVisualInkContentPartProperties?)GetProperty<NonVisualInkContentPartProperties?>(GetBackstageElement()?.NonVisualInkContentPartProperties);
    set => UpdateField(ref _NonVisualInkContentPartProperties, value, nameof(NonVisualInkContentPartProperties));
  }

  private NonVisualInkContentPartProperties? _NonVisualInkContentPartProperties;
}