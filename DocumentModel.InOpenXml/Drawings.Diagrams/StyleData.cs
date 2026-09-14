namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the StyleData Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.DataModel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.StyleData))]
[DataContract]
[XmlRoot("StyleData", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(LayoutDefinition))]
public partial class StyleData : SampleDataType
{
}
