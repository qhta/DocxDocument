namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
///   Represents a linked text box within a WordprocessingML document, enabling the chaining of text across multiple text boxes for advanced text flow and layout scenarios.
///   Provides properties for identifying and sequencing linked text boxes, as well as extension data for OfficeArt compatibility.
/// </summary>
[OpenXmlType(typeof(DXO10WDS.LinkedTextBox))]
[DataContract]
[XmlRoot("LinkedTextBox", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingShape))]
public partial class LinkedTextBox: ModelElement<DXO10WDS.LinkedTextBox>, DMD.IOfficeArtExtendableElement
{
  /// <summary>
  ///   Unique identifier for the linked text box, distinguishing it from other text boxes in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.LinkedTextBox.Id))]
  public UInt16? Id
  {
    get => GetProperty<UInt16>(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt16? _Id;

  /// <summary>
  ///   Sequence number of the linked text box, indicating its order in a chain of linked text boxes for text flow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.LinkedTextBox.Sequence))]
  public UInt16? Sequence
  {
    get => GetProperty<UInt16>(ref _Sequence, GetBackstageObject()?.Sequence);
    set => SetProperty(ref _Sequence, value);
  }
  private UInt16? _Sequence;

  /// <summary>
  ///   List of OfficeArt extension elements for the linked text box, allowing for future extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.LinkedTextBox.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<DMD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}