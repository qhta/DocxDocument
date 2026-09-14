namespace DocumentModel.Drawings;

/// <summary>
/// Represents normal background properties, including an optional list of OfficeArt extensions for additional customization.
/// </summary>
[OpenXmlType(typeof(DXO21DL.BackgroundNormalProperties))]
[DataContract]
[XmlRoot("BackgroundNormalProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(LiveFeedBackgroundProperties))]
public partial class BackgroundNormalProperties: ModelElement<DXO21DL.BackgroundNormalProperties>,
  IOfficeArtExtendableElement
{
  /// <summary>
  /// List of OfficeArt extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DL.BackgroundNormalProperties.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}