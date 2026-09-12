namespace DocumentModel.Drawings;
/// <summary>
///   Defines the NonVisualGroupDrawingShapeProperties Class.
/// </summary>
[OpenXmlType(typeof(DXOD.NonVisualGroupDrawingShapeProperties))]
public abstract partial class NonVisualGroupDrawingShapeProperties<T> : ModelElement<DXOD.NonVisualGroupDrawingShapeProperties>
{
  /// <summary>
  ///   GroupShapeLocks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.NonVisualGroupDrawingShapeProperties.GroupShapeLocks))]
  public GroupShapeLocks? GroupShapeLocks
  {
    get => GetProperty(ref _GroupShapeLocks, GetBackstageObject()?.GroupShapeLocks);
    set => SetProperty(ref _GroupShapeLocks, value);
  }
  private GroupShapeLocks? _GroupShapeLocks;

  /// <summary>
  ///   NonVisualGroupDrawingShapePropsExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.NonVisualGroupDrawingShapeProperties.NonVisualGroupDrawingShapePropsExtensionList))]
  public NonVisualGroupDrawingShapePropsExtensionList? NonVisualGroupDrawingShapePropsExtensionList
  {
    get => GetProperty(ref _NonVisualGroupDrawingShapePropsExtensionList, GetBackstageObject()?.NonVisualGroupDrawingShapePropsExtensionList);
    set => SetProperty(ref _NonVisualGroupDrawingShapePropsExtensionList, value);
  }
  private NonVisualGroupDrawingShapePropsExtensionList? _NonVisualGroupDrawingShapePropsExtensionList;
}