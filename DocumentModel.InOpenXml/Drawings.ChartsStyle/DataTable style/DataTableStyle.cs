namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Describes the style configuration for a chart's data table.
/// </summary>
[DataContract]
[XmlRoot("DataTableStyle", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class DataTableStyle : StyleEntry
{
}