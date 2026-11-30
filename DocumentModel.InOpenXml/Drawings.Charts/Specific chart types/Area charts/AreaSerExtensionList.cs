namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of area chart series extensions.
/// </summary>
[DataContract]
[XmlRoot("AreaSerExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class AreaSerExtensionList : ModelElementCollection<AreaSerExtension>
{
}