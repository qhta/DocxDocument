namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the ScriptLink Class.
/// </summary>
[OpenXmlType(typeof(DXOY21SL.ScriptLink))]
[DataContract]
[XmlRoot("ScriptLink", Namespace = "DocumentModel.Drawings.Office.ScriptLink")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMD.NonVisualDrawingPropertiesExtension))]
[ChildOf(typeof(DMD.NonVisualDrawingPropertiesExtension<>))]
public partial class ScriptLink: ModelElement<DXOY21SL.ScriptLink>
{
  /// <summary>
  ///   val
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOY21SL.ScriptLink.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;

  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOY21SL.ScriptLink.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}