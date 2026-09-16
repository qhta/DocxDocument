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
    get => GetElement(ref _BackgroundNormalProperties, GetBackstageObject(), typeof(DXO21DL.BackgroundNormalProperties));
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
    get => GetElement(ref _BackgroundRemovedProperties, GetBackstageObject(), typeof(DXO21DL.BackgroundRemovedProperties));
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
    get => GetElement(ref _BackgroundBlurProperties, GetBackstageObject(), typeof(DXO21DL.BackgroundBlurProperties));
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
    get => GetElement(ref _BackgroundCustomProperties, GetBackstageObject(), typeof(DXO21DL.BackgroundCustomProperties));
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
    get => GetElement(ref _OfficeArtExtensionList, GetBackstageObject(), typeof(DXO21DL.OfficeArtExtensionList));
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
