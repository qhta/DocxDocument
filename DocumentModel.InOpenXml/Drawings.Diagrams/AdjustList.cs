namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Shape Adjust List.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Adjust</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.AdjustList))]
[DataContract]
[XmlRoot("AdjustList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(Shape))]
public partial class AdjustList : ModelElementCollection<Adjust, DXDD.AdjustList, DXDD.Adjust>
{
}
