namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the configuration for a document part object content control in a structured document tag (SDT) in a Wordprocessing document.
/// This class provides properties for filtering document parts by gallery and category, and for indicating built-in document parts, enabling advanced customization and management of document part selection in SDTs.
/// </summary>
[OpenXmlType(typeof(DXW.SdtContentDocPartObject))]
[DataContract]
[XmlRoot("SdtContentDocPartObject", Namespace = "DocumentModel.Wordprocessing")]
public partial class SdtContentDocPartObject: ModelElement<DXW.SdtContentDocPartObject>
{
  /// <summary>
  /// Document part gallery filter, specifying the gallery to filter document parts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDocPartObject.DocPartGallery))]
  public string? DocPartGallery
  {
    get => GetStringProperty(ref _DocPartGallery, GetBackstageElement()?.DocPartGallery);
    set => UpdateStringField(ref _DocPartGallery, value);
  }

  private string? _DocPartGallery;

  /// <summary>
  /// Document part category filter, specifying the category to filter document parts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDocPartObject.DocPartCategory))]
  public string? DocPartCategory
  {
    get => GetStringProperty(ref _DocPartCategory, GetBackstageElement()?.DocPartCategory);
    set => UpdateStringField(ref _DocPartCategory, value);
  }

  private string? _DocPartCategory;

  /// <summary>
  /// Indicates whether the document part is built-in and unique.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDocPartObject.DocPartUnique))]
  public bool? DocPartUnique
  {
    get => GetValueProperty<bool>(ref _DocPartUnique, GetBackstageElement()?.DocPartUnique);
    set => UpdateField(ref _DocPartUnique, value);
  }

  private bool? _DocPartUnique;
}