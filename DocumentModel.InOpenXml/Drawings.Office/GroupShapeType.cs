namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the GroupShapeType Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Office.GroupShape</description></item>
/// <item><description>DocumentModel.Drawings.Office.GroupShapeNonVisualProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.GroupShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.Shape</description></item>
/// <item><description>DocumentModel.OfficeArtExtensionList</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.GroupShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.GroupShapeType))]
[DataContract]
[XmlRoot("GroupShapeType", Namespace = "DocumentModel.Drawings.Office")]
public partial class GroupShapeType: ModelElement<DXOD.GroupShapeType>
{
  /// <summary>
  ///   GroupShapeNonVisualProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShapeType.GroupShapeNonVisualProperties))]
  public GroupShapeNonVisualProperties? GroupShapeNonVisualProperties
  {
    get => GetProperty<GroupShapeNonVisualProperties>(ref _GroupShapeNonVisualProperties, GetBackstageObject()?.GroupShapeNonVisualProperties);
    set => SetProperty(ref _GroupShapeNonVisualProperties, value);
  }
  private GroupShapeNonVisualProperties? _GroupShapeNonVisualProperties;

  /// <summary>
  ///   GroupShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShapeType.GroupShapeProperties))]
  public GroupShapeProperties? GroupShapeProperties
  {
    get => GetProperty<GroupShapeProperties>(ref _GroupShapeProperties, GetBackstageObject()?.GroupShapeProperties);
    set => SetProperty(ref _GroupShapeProperties, value);
  }
  private GroupShapeProperties? _GroupShapeProperties;
}
