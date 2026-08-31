namespace DocumentModel.Drawings.Office.ScriptLink;

/// <summary>
///   Defines the ScriptLink Class.
/// </summary>
[OpenXmlType(typeof(DXOY21SL.ScriptLink))]
[DataContract]
[XmlRoot("ScriptLink", Namespace = "DocumentModel.Drawings.Office.ScriptLink")]
public partial class ScriptLink: ModelElement<DXOY21SL.ScriptLink>
{
  /// <summary>
  ///   val
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOY21SL.ScriptLink.Val))]
  public string? Val
  {
    get => _Val ??= (string?)GetProperty<string?>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value, nameof(Val));
  }

  private string? _Val;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOY21SL.ScriptLink.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => _OfficeArtExtensionList ??=
      (OfficeArtExtensionList?)GetProperty<OfficeArtExtensionList?>(GetBackstageElement()?.OfficeArtExtensionList);
    set => UpdateField(ref _OfficeArtExtensionList, value, nameof(OfficeArtExtensionList));
  }

  private OfficeArtExtensionList? _OfficeArtExtensionList;
}