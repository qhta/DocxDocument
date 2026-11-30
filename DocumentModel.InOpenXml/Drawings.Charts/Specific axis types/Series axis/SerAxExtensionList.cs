namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of series axis extensions.
/// </summary>
[DataContract]
[XmlRoot("SerAxExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SerAxExtensionList : ModelElementCollection<SerAxExtension>
{
}