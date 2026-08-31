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
    get => _SrcUrl ??= (string?)GetProperty<string?>(GetBackstageElement()?.SrcUrl);
    set => UpdateField(ref _SrcUrl, value, nameof(SrcUrl));
  }

  private string? _SrcUrl;

  /// <summary>
  ///   type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXODY21OE.OEmbedShared.Type))]
  public string? Type
  {
    get => _Type ??= (string?)GetProperty<string?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private string? _Type;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXODY21OE.OEmbedShared.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => _OfficeArtExtensionList ??=
      (OfficeArtExtensionList?)GetProperty<OfficeArtExtensionList?>(GetBackstageElement()?.OfficeArtExtensionList);
    set => UpdateField(ref _OfficeArtExtensionList, value, nameof(OfficeArtExtensionList));
  }

  private OfficeArtExtensionList? _OfficeArtExtensionList;
}