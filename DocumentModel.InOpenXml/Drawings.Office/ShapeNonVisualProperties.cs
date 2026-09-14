namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the ShapeNonVisualProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.NonVisualDrawingShapeProperties<T></description></item>
/// <item><description>DocumentModel.Drawings.Office.NonVisualDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.NonVisualDrawingShapeProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.NonVisualDrawingShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.ShapeNonVisualProperties))]
[DataContract]
[XmlRoot("ShapeNonVisualProperties", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(Shape))]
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
