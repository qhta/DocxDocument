namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a shape in chart drawings, including general drawing properties and shape-specific drawing settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualShapeDrawingProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.NonVisualShapeProperties))]
[DataContract]
[XmlRoot("NonVisualShapeProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(Shape))]
public partial class NonVisualShapeProperties: ModelElement<DXDCD.NonVisualShapeProperties>
{
  /// <summary>
  /// General non-visual properties for the shape, such as identifier, name, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualShapeProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual drawing properties specific to the shape, including text box indication, locking options, and extension data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualShapeProperties.NonVisualShapeDrawingProperties))]
  public NonVisualShapeDrawingProperties? NonVisualShapeDrawingProperties
  {
    get => GetProperty<NonVisualShapeDrawingProperties>(ref _NonVisualShapeDrawingProperties, GetBackstageObject()?.NonVisualShapeDrawingProperties);
    set => SetProperty(ref _NonVisualShapeDrawingProperties, value);
  }
  private NonVisualShapeDrawingProperties? _NonVisualShapeDrawingProperties;
}
