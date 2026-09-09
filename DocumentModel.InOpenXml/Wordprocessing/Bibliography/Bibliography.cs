namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents the bibliography and citation management system in a document.
/// </summary>
/// <remarks>
///   The Bibliography interface provides access to the sources, citations, and formatting
///   used for managing references in academic and professional documents. It corresponds
///   to the Microsoft.Office.Interop.Word.Bibliography class.
/// </remarks>
[DataContract]
[XmlRoot("Bibliography", Namespace = "DocumentModel.Wordprocessing")]
public partial class Bibliography : ModelElement<DX.OpenXmlCompositeElement>
{
  /// <summary>
  ///   Gets the collection of all sources (references) available in the document.
  /// </summary>
  /// <remarks>
  ///   Sources represent the bibliographic references that can be cited in the document.
  ///   Each source contains metadata such as author, title, year, publisher, etc.
  /// </remarks>
  [DataMember]
  [OpenXmlElement(typeof(DXB.Sources))]
  public Sources? Sources
  {
    get => GetElement<Sources?, DXB.Sources>(ref _Sources, GetBackstageElement());
    set => SetProperty(ref _Sources, value);
  }
  private Sources? _Sources;
}