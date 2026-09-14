namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the GroupShapeNonVisualProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.NonVisualGroupDrawingShapeProperties<T></description></item>
/// <item><description>DocumentModel.Drawings.Office.NonVisualDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.NonVisualGroupDrawingShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.GroupShapeNonVisualProperties))]
[DataContract]
[XmlRoot("GroupShapeNonVisualProperties", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(GroupShape))]
[ChildOf(typeof(GroupShapeType))]
[ChildOf(typeof(ShapeTree))]
public partial class GroupShapeNonVisualProperties: ModelElement<DXOD.GroupShapeNonVisualProperties>
{
  /// <summary>
  ///   NonVisualDrawingProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShapeNonVisualProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  ///   NonVisualGroupDrawingShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShapeNonVisualProperties.NonVisualGroupDrawingShapeProperties))]
  public NonVisualGroupDrawingShapeProperties? NonVisualGroupDrawingShapeProperties
  {
    get => GetProperty<NonVisualGroupDrawingShapeProperties>(ref _NonVisualGroupDrawingShapeProperties, GetBackstageObject()?.NonVisualGroupDrawingShapeProperties);
    set => SetProperty(ref _NonVisualGroupDrawingShapeProperties, value);
  }
  private NonVisualGroupDrawingShapeProperties? _NonVisualGroupDrawingShapeProperties;
}
