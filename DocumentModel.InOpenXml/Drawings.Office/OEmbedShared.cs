namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the OEmbedShared Class.
/// </summary>
[OpenXmlType(typeof(DXODY21OE.OEmbedShared))]
[DataContract]
[XmlRoot("OEmbedShared", Namespace = "DocumentModel.Drawings.Office.OEmbed")]
[ChildOf(typeof(DMD.BlipExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class OEmbedShared: ModelElement<DXODY21OE.OEmbedShared>
{
  /// <summary>
  ///   srcUrl
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXODY21OE.OEmbedShared.SrcUrl))]
  public string? SrcUrl
  {
    get => GetProperty(ref _SrcUrl, GetBackstageObject()?.SrcUrl);
    set => SetProperty(ref _SrcUrl, value);
  }
  private string? _SrcUrl;

  /// <summary>
  ///   type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXODY21OE.OEmbedShared.Type))]
  public string? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private string? _Type;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXODY21OE.OEmbedShared.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}