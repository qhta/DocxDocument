namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of data labels extension elements.
/// </summary>
[DataContract]
[XmlRoot("DLblsExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DLblsExtensionList : ModelElementCollection<DataLabelsExtension>
{
}