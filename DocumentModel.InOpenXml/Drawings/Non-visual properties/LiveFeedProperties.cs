namespace DocumentModel.Drawings;

/// <summary>
///   Represents properties for a live feed in DrawingML, including background formatting and extension data for advanced video or dynamic content scenarios.
///   Enables configuration of live video backgrounds and extensibility for additional live feed features in Office documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.LiveFeedBackgroundProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO21DL.LiveFeedProperties))]
[DataContract]
[XmlRoot("LiveFeedProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualPicturePropertiesExtension))]
public partial class LiveFeedProperties: ModelElement<DXO21DL.LiveFeedProperties>, IOfficeArtExtendableElement
{
  /// <summary>
  ///   Background formatting properties for the live feed, specifying fill, color, and visual effects for the video or dynamic content background.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DL.LiveFeedProperties.LiveFeedBackgroundProperties))]
  public LiveFeedBackgroundProperties? LiveFeedBackgroundProperties
  {
    get => GetProperty<LiveFeedBackgroundProperties>(ref _LiveFeedBackgroundProperties, GetBackstageObject()?.LiveFeedBackgroundProperties);
    set => SetProperty(ref _LiveFeedBackgroundProperties, value);
  }
  private LiveFeedBackgroundProperties? _LiveFeedBackgroundProperties;

  /// <summary>
  ///   List of OfficeArt extension elements for the live feed, supporting extensibility and application-specific live feed data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DL.LiveFeedProperties.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
