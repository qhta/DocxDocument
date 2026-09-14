namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents entry categorization for document parts in a WordprocessingML document.
/// This class provides properties for the category name and associated gallery, enabling advanced organization and classification of document entries for templates, building blocks, and other reusable content.
/// </summary>
[OpenXmlType(typeof(DXW.Category))]
[DataContract]
[XmlRoot("Category", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocPartProperties))]
public partial class Category: ModelElement<DXW.Category>
{
  /// <summary>
  /// Name of the category associated with the entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Category.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Gallery associated with the entry, specifying the type of document part gallery.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Category.Gallery))]
  public DocPartGalleryType? Gallery
  {
    get => GetProperty<DocPartGalleryType>(ref _Gallery, GetBackstageObject()?.Gallery);
    set => SetProperty(ref _Gallery, value);
  }
  private DocPartGalleryType? _Gallery;
}