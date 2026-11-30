namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of pie chart series extensions.
/// </summary>
[DataContract]
[XmlRoot("PieSerExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PieSerExtensionList : ModelElementCollection<PieSerExtension>
{
}