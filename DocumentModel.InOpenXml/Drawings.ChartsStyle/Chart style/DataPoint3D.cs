namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Represents the style configurations for data points in 3D charts.
/// </summary>
[DataContract]
[XmlRoot("DataPoint3D", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class DataPoint3D : StyleEntry
{
}