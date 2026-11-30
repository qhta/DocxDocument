namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of automatic caption definitions for Wordprocessing documents.
/// </summary>
[OpenXmlType(typeof(DXW.AutoCaptions))]
[DataContract]
[XmlRoot("AutoCaptions", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
[DirectAccess(false)]
public partial class AutoCaptions : ModelElementCollection<AutoCaption, DXW.AutoCaptions, DXW.AutoCaption>
{
  /// <summary>
  /// Initializes a new instance of the <see cref = "AutoCaptions"/> class.
  /// </summary>
  public AutoCaptions()
  {
  }

}