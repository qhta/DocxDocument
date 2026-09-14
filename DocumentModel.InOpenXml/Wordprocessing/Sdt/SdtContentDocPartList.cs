namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the configuration for a document part list content control in a structured document tag (SDT) in a Wordprocessing document.
/// This class provides properties for filtering document parts by gallery and category, and for indicating built-in document parts, enabling advanced customization and management of document part selection in SDTs.
/// </summary>
[OpenXmlType(typeof(DXW.SdtContentDocPartList))]
[DataContract]
[XmlRoot("SdtContentDocPartList", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(SdtProperties))]
public partial class SdtContentDocPartList: ModelElement<DXW.SdtContentDocPartList>
{
  /// <summary>
  /// Document part gallery filter, specifying the gallery to filter document parts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDocPartList.DocPartGallery))]
  public string? DocPartGallery
  {
    get => GetProperty(ref _DocPartGallery, GetBackstageObject()?.DocPartGallery);
    set => SetProperty(ref _DocPartGallery, value);
  }
  private string? _DocPartGallery;

  /// <summary>
  /// Document part category filter, specifying the category to filter document parts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDocPartList.DocPartCategory))]
  public string? DocPartCategory
  {
    get => GetProperty(ref _DocPartCategory, GetBackstageObject()?.DocPartCategory);
    set => SetProperty(ref _DocPartCategory, value);
  }
  private string? _DocPartCategory;

  /// <summary>
  /// Indicates whether the document part is built-in and unique.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDocPartList.DocPartUnique))]
  public bool? DocPartUnique
  {
    get => GetProperty<bool>(ref _DocPartUnique, GetBackstageObject()?.DocPartUnique);
    set => SetProperty(ref _DocPartUnique, value);
  }
  private bool? _DocPartUnique;
}