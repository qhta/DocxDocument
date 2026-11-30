namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a table of data label field entries for a chart.
///   This class provides a collection of <see cref = "DataLabelFieldTableEntry"/> elements, each defining a field used in custom data labels.
///   The data label field table enables advanced customization of label content by specifying individual fields and their formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabelFieldTableEntry</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DC.DataLabelFieldTable))]
[DataContract]
[XmlRoot("DataLabelFieldTable", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataLabelExtension))]
[ChildOf(typeof(DataLabelsExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class DataLabelFieldTable : ModelElementCollection<DataLabelFieldTableEntry, DXO13DC.DataLabelFieldTable, DXO13DC.DataLabelFieldTableEntry>
{
}
