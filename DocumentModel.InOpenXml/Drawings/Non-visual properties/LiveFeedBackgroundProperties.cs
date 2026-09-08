namespace DocumentModel.Drawings;
/// <summary>
///   Represents background properties for a live feed, including normal, removed, blur, custom, and extension settings.
/// </summary>
[OpenXmlType(typeof(DXO21DL.LiveFeedBackgroundProperties))]
[DataContract]
[XmlRoot("LiveFeedBackgroundProperties", Namespace = "DocumentModel.Drawings")]
public partial class LiveFeedBackgroundProperties : ModelElement<DXO21DL.LiveFeedBackgroundProperties>
{
  /// <summary>
  ///   Properties for a normal background in the live feed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.BackgroundNormalProperties))]
  public BackgroundNormalProperties? BackgroundNormalProperties { get => _BackgroundNormalProperties; set => UpdateField(ref _BackgroundNormalProperties, value); }
  private BackgroundNormalProperties? _BackgroundNormalProperties;

  /// <summary>
  ///   Properties for a removed background in the live feed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.BackgroundRemovedProperties))]
  public BackgroundRemovedProperties? BackgroundRemovedProperties { get => _BackgroundRemovedProperties; set => UpdateField(ref _BackgroundRemovedProperties, value); }
  private BackgroundRemovedProperties? _BackgroundRemovedProperties;

  /// <summary>
  ///   Properties for a blurred background in the live feed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.BackgroundBlurProperties))]
  public BackgroundBlurProperties? BackgroundBlurProperties { get => _BackgroundBlurProperties; set => UpdateField(ref _BackgroundBlurProperties, value); }
  private BackgroundBlurProperties? _BackgroundBlurProperties;

  /// <summary>
  ///   Properties for a custom background in the live feed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.BackgroundCustomProperties))]
  public BackgroundCustomProperties? BackgroundCustomProperties { get => _BackgroundCustomProperties; set => UpdateField(ref _BackgroundCustomProperties, value); }
  private BackgroundCustomProperties? _BackgroundCustomProperties;

  /// <summary>
  ///   List of extension elements for additional background properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DL.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList { get => _OfficeArtExtensionList; set => UpdateField(ref _OfficeArtExtensionList, value); }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}