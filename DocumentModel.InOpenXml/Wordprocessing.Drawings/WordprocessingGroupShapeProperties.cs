using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Specific DXO10WDG.GroupShapeProperties mapping class.
/// </summary>
[OpenXmlType(typeof(DXO10WDG.GroupShapeProperties))]
[DataContract]
[XmlRoot("WordprocessingGroupShapeProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMWD.WordprocessingGroup))]
public partial class WordprocessingGroupShapeProperties: GroupShapeProperties<DXO10WDG.GroupShapeProperties>
{

}