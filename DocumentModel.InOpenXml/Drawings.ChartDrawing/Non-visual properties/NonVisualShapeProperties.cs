namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a shape in chart drawings, including general drawing properties and shape-specific drawing settings.
/// </summary>
[OpenXmlType(typeof(DXDCD.NonVisualShapeProperties))]
[DataContract]
[XmlRoot("NonVisualShapeProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
public partial class NonVisualShapeProperties: ModelElement<DXDCD.NonVisualShapeProperties>
{
  /// <summary>
  /// General non-visual properties for the shape, such as identifier, name, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualShapeProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => _NonVisualDrawingProperties ??=
      (NonVisualDrawingProperties?)GetProperty<NonVisualDrawingProperties?>(GetBackstageElement()?.NonVisualDrawingProperties);
    set => UpdateField(ref _NonVisualDrawingProperties, value, nameof(NonVisualDrawingProperties));
  }

  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual drawing properties specific to the shape, including text box indication, locking options, and extension data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualShapeProperties.NonVisualShapeDrawingProperties))]
  public NonVisualShapeDrawingProperties? NonVisualShapeDrawingProperties
  {
    get => _NonVisualShapeDrawingProperties ??=
      (NonVisualShapeDrawingProperties?)GetProperty<NonVisualShapeDrawingProperties?>(GetBackstageElement()?.NonVisualShapeDrawingProperties);
    set => UpdateField(ref _NonVisualShapeDrawingProperties, value, nameof(NonVisualShapeDrawingProperties));
  }

  private NonVisualShapeDrawingProperties? _NonVisualShapeDrawingProperties;
}