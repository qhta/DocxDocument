namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the SampleData Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.DataModel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.SampleData))]
[DataContract]
[XmlRoot("SampleData", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(LayoutDefinition))]
public partial class SampleData : SampleDataType
{
}
