namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents a type definition for a group of drawing elements in a Wordprocessing document.
/// This class provides access to non-visual properties and group properties, enabling configuration and management of grouped graphical content.
/// </summary>
[OpenXmlType(typeof(DXO10WDG.WordprocessingGroupType))]
public abstract partial class WordprocessingGroupType<T> : ModelElementWithItems<T> where T : DXO10WDG.WordprocessingGroupType
{
  /// <summary>
  /// Non-visual properties for the group type, including identifiers, names, and descriptive information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDG.WordprocessingGroupType.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual properties specific to group drawing shapes, such as locking and extension settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDG.WordprocessingGroupType.NonVisualGroupDrawingShapeProperties))]
  public NonVisualGroupDrawingShapeProperties? NonVisualGroupDrawingShapeProperties
  {
    get => GetProperty(ref _NonVisualGroupDrawingShapeProperties, GetBackstageObject()?.NonVisualGroupDrawingShapeProperties);
    set => SetProperty(ref _NonVisualGroupDrawingShapeProperties, value);
  }
  private NonVisualGroupDrawingShapeProperties? _NonVisualGroupDrawingShapeProperties;

  /// <summary>
  /// Properties for the group shape, including layout, transformation, and grouping behavior.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDG.WordprocessingGroupType.GroupShapeProperties))]
  public GroupShapeProperties? GroupShapeProperties
  {
    get => GetProperty(ref _GroupShapeProperties, GetBackstageObject()?.GroupShapeProperties);
    set => SetProperty(ref _GroupShapeProperties, value);
  }
  private GroupShapeProperties? _GroupShapeProperties;
}