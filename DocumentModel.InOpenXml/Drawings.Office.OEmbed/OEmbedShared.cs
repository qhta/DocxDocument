namespace DocumentModel.Drawings.Office.OEmbed;

/// <summary>
///   Defines the OEmbedShared Class.
/// </summary>
[OpenXmlType(typeof(DXODY21OE.OEmbedShared))]
[DataContract]
[XmlRoot("OEmbedShared", Namespace = "DocumentModel.Drawings.Office.OEmbed")]
public partial class OEmbedShared: ModelElement<DXODY21OE.OEmbedShared>
{
  /// <summary>
  ///   srcUrl
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXODY21OE.OEmbedShared.SrcUrl))]
  public string? SrcUrl
  {
    get => GetStringProperty(ref _SrcUrl, GetBackstageElement()?.SrcUrl);
    set => UpdateStringField(ref _SrcUrl, value);
  }

  private string? _SrcUrl;

  /// <summary>
  ///   type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXODY21OE.OEmbedShared.Type))]
  public string? Type
  {
    get => GetStringProperty(ref _Type, GetBackstageElement()?.Type);
    set => UpdateStringField(ref _Type, value);
  }

  private string? _Type;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXODY21OE.OEmbedShared.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageElement()?.OfficeArtExtensionList);
    set => UpdateField(ref _OfficeArtExtensionList, value);
  }

  private OfficeArtExtensionList? _OfficeArtExtensionList;
}