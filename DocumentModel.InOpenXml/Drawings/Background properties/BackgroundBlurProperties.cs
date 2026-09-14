namespace DocumentModel.Drawings;

/// <summary>
/// Represents background blur properties, including an optional list of OfficeArt extensions for additional customization.
/// </summary>
[OpenXmlType(typeof(DXO21DL.BackgroundBlurProperties))]
[DataContract]
[XmlRoot("BackgroundBlurProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(LiveFeedBackgroundProperties))]
public partial class BackgroundBlurProperties: ModelElement<DXO21DL.BackgroundBlurProperties>,
  IOfficeArtExtendableElement
{
  /// <summary>
  /// List of OfficeArt extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DL.BackgroundBlurProperties.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}