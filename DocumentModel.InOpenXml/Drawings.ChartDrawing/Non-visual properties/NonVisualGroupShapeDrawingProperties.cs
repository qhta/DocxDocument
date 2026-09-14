namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a group shape in chart drawings, including locking options and extension data for group-level settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.GroupShapeLocks</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualGroupDrawingShapePropsExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.NonVisualGroupShapeDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualGroupShapeDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
public partial class NonVisualGroupShapeDrawingProperties: ModelElement<DXD.NonVisualGroupShapeDrawingProperties>
{
  /// <summary>
  /// Specifies locking options that restrict editing or manipulation of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualGroupShapeDrawingProperties.GroupShapeLocks))]
  public GroupShapeLocks? GroupShapeLocks
  {
    get => GetProperty<GroupShapeLocks>(ref _GroupShapeLocks, GetBackstageObject()?.GroupShapeLocks);
    set => SetProperty(ref _GroupShapeLocks, value);
  }
  private GroupShapeLocks? _GroupShapeLocks;

  /// <summary>
  /// Extension list for additional or future non-visual group shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualGroupShapeDrawingProperties.NonVisualGroupDrawingShapePropsExtensionList))]
  public NonVisualGroupDrawingShapePropsExtensionList? NonVisualGroupDrawingShapePropsExtensionList
  {
    get => GetProperty<NonVisualGroupDrawingShapePropsExtensionList>(ref _NonVisualGroupDrawingShapePropsExtensionList, GetBackstageObject()
        ?.NonVisualGroupDrawingShapePropsExtensionList);
    set => SetProperty(ref _NonVisualGroupDrawingShapePropsExtensionList, value);
  }
  private NonVisualGroupDrawingShapePropsExtensionList? _NonVisualGroupDrawingShapePropsExtensionList;
}
