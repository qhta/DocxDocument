namespace DocumentModel.Drawings;
/// <summary>
///   Represents background properties for a live feed, including normal, removed, blur, custom, and extension settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BackgroundBlurProperties</description></item>
/// <item><description>DocumentModel.Drawings.BackgroundCustomProperties</description></item>
/// <item><description>DocumentModel.Drawings.BackgroundNormalProperties</description></item>
/// <item><description>DocumentModel.Drawings.BackgroundRemovedProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO21DL.LiveFeedBackgroundProperties))]
[DataContract]
[XmlRoot("LiveFeedBackgroundProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(LiveFeedProperties))]
public partial class LiveFeedBackgroundProperties : ModelElement<DXO21DL.LiveFeedBackgroundProperties>
{
  /// <summary>
  ///   Properties for a normal background in the live feed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.BackgroundNormalProperties))]
  public BackgroundNormalProperties? BackgroundNormalProperties
  {
    get => GetElement<BackgroundNormalProperties?, DXO21DL.BackgroundNormalProperties>(ref _BackgroundNormalProperties, GetBackstageObject());
    set => SetProperty(ref _BackgroundNormalProperties, value);
  }
  private BackgroundNormalProperties? _BackgroundNormalProperties;

  /// <summary>
  ///   Properties for a removed background in the live feed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.BackgroundRemovedProperties))]
  public BackgroundRemovedProperties? BackgroundRemovedProperties
  {
    get => GetElement<BackgroundRemovedProperties?, DXO21DL.BackgroundRemovedProperties>(ref _BackgroundRemovedProperties, GetBackstageObject());
    set => SetProperty(ref _BackgroundRemovedProperties, value);
  }
  private BackgroundRemovedProperties? _BackgroundRemovedProperties;

  /// <summary>
  ///   Properties for a blurred background in the live feed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.BackgroundBlurProperties))]
  public BackgroundBlurProperties? BackgroundBlurProperties
  {
    get => GetElement<BackgroundBlurProperties?, DXO21DL.BackgroundBlurProperties>(ref _BackgroundBlurProperties, GetBackstageObject());
    set => SetProperty(ref _BackgroundBlurProperties, value);
  }
  private BackgroundBlurProperties? _BackgroundBlurProperties;

  /// <summary>
  ///   Properties for a custom background in the live feed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.BackgroundCustomProperties))]
  public BackgroundCustomProperties? BackgroundCustomProperties
  {
    get => GetElement<BackgroundCustomProperties?, DXO21DL.BackgroundCustomProperties>(ref _BackgroundCustomProperties, GetBackstageObject());
    set => SetProperty(ref _BackgroundCustomProperties, value);
  }
  private BackgroundCustomProperties? _BackgroundCustomProperties;

  /// <summary>
  ///   List of extension elements for additional background properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement<OfficeArtExtensionList?, DXO21DL.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject());
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
