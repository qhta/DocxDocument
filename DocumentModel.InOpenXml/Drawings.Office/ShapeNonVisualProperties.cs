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
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  ///   NonVisualDrawingShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.ShapeNonVisualProperties.NonVisualDrawingShapeProperties))]
  public NonVisualDrawingShapeProperties? NonVisualDrawingShapeProperties
  {
    get => GetProperty<NonVisualDrawingShapeProperties>(ref _NonVisualDrawingShapeProperties, GetBackstageObject()?.NonVisualDrawingShapeProperties);
    set => SetProperty(ref _NonVisualDrawingShapeProperties, value);
  }
  private NonVisualDrawingShapeProperties? _NonVisualDrawingShapeProperties;
}