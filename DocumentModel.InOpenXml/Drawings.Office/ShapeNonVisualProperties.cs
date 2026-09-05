namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the ShapeNonVisualProperties Class.
/// </summary>
[OpenXmlType(typeof(DXOD.ShapeNonVisualProperties))]
[DataContract]
[XmlRoot("ShapeNonVisualProperties", Namespace = "DocumentModel.Drawings.Office")]
public partial class ShapeNonVisualProperties: ModelElement<DXOD.ShapeNonVisualProperties>
{
  /// <summary>
  ///   NonVisualDrawingProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.ShapeNonVisualProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageElement()?.NonVisualDrawingProperties);
    set => UpdateField(ref _NonVisualDrawingProperties, value, nameof(NonVisualDrawingProperties));
  }

  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  ///   NonVisualDrawingShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.ShapeNonVisualProperties.NonVisualDrawingShapeProperties))]
  public NonVisualDrawingShapeProperties? NonVisualDrawingShapeProperties
  {
    get => GetProperty<NonVisualDrawingShapeProperties>(ref _NonVisualDrawingShapeProperties, GetBackstageElement()?.NonVisualDrawingShapeProperties);
    set => UpdateField(ref _NonVisualDrawingShapeProperties, value, nameof(NonVisualDrawingShapeProperties));
  }

  private NonVisualDrawingShapeProperties? _NonVisualDrawingShapeProperties;
}