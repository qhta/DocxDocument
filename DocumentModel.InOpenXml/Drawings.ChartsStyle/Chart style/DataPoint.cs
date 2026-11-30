namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
///   Represents the style configuration for data points.
/// </summary>
[DataContract]
[XmlRoot("DataPoint", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class DataPoint : StyleEntry
{
}