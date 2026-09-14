namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the ColorData Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.DataModel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.ColorData))]
[DataContract]
[XmlRoot("ColorData", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(LayoutDefinition))]
public partial class ColorData : SampleDataType
{
}
