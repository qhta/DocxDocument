namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents entry categorization for document parts in a WordprocessingML document.
/// This class provides properties for the category name and associated gallery, enabling advanced organization and classification of document entries for templates, building blocks, and other reusable content.
/// </summary>
[OpenXmlType(typeof(DXW.Category))]
[DataContract]
[XmlRoot("Category", Namespace = "DocumentModel.Wordprocessing")]
public partial class Category: ModelElement<DXW.Category>
{
  /// <summary>
  /// Name of the category associated with the entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Category.Name))]
  public string? Name
  {
    get => _Name ??= (string?)GetProperty<string?>(GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  /// Gallery associated with the entry, specifying the type of document part gallery.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Category.Gallery))]
  public DocPartGalleryType? Gallery
  {
    get => _Gallery ??= (DocPartGalleryType?)GetProperty<DocPartGalleryType?>(GetBackstageElement()?.Gallery);
    set => UpdateField(ref _Gallery, value, nameof(Gallery));
  }

  private DocPartGalleryType? _Gallery;
}