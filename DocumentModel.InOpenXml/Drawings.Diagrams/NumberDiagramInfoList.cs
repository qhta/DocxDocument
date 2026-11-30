namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the NumberDiagramInfoList Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.NumberDiagramInfo</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO19DD1.NumberDiagramInfoList))]
[DataContract]
[XmlRoot("NumberDiagramInfoList", Namespace = "DocumentModel.Drawings.Diagram1")]
[ChildOf(typeof(DiagramDefinitionExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class NumberDiagramInfoList : ModelElementCollection<NumberDiagramInfo, DXO19DD1.NumberDiagramInfoList, DXO19DD1.NumberDiagramInfo>
{
}
