namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents advanced information for a text box in a Wordprocessing document.
/// This class provides properties for identifying the text box, accessing its content, and managing associated OfficeArt extensions, enabling advanced text box configuration and extensibility.
/// </summary>
[OpenXmlType(typeof(DXO10WDS.TextBoxInfo2))]
[DataContract]
[XmlRoot("TextBoxInfo2", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingShape))]
public partial class TextBoxInfo2: ModelElement<DXO10WDS.TextBoxInfo2>, DMD.IOfficeArtExtendableElement
{
  /// <summary>
  /// The unique identifier for the text box, used to distinguish it from other text boxes in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.TextBoxInfo2.Id))]
  public UInt16? Id
  {
    get => GetProperty<UInt16>(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt16? _Id;

  /// <summary>
  /// The content of the text box, including text and formatting information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.TextBoxInfo2.TextBoxContent))]
  public TextBoxContent? TextBoxContent
  {
    get => GetProperty<TextBoxContent>(ref _TextBoxContent, GetBackstageObject()?.TextBoxContent);
    set => SetProperty(ref _TextBoxContent, value);
  }
  private TextBoxContent? _TextBoxContent;

  /// <summary>
  /// List of OfficeArt extensions associated with the text box, allowing for additional properties and behaviors to be defined.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.TextBoxInfo2.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<DMD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}