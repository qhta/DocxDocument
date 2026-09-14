namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the fit text effect for a text run, enabling the text to be compressed or expanded to fit a specified width.
/// This class provides properties for identifying the fit text run and specifying the target width in twips, allowing advanced text layout control in WordprocessingML documents.
/// </summary>
[OpenXmlType(typeof(DXW.FitText))]
[DataContract]
[XmlRoot("FitText", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(NumberingSymbolRunProperties))]
[ChildOf(typeof(ParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousRunProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(StyleRunProperties))]
[ChildOf(typeof(TableStyleRunProperties))]
public partial class FitText: ModelElement<DXW.FitText>
{
  /// <summary>
  /// Identifier for the fit text run, used to distinguish multiple fit text effects within the same document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FitText.Id))]
  public Int32? Id
  {
    get => GetProperty<int>(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private Int32? _Id;

  /// <summary>
  /// Target width for the fit text effect, specified in twips. The text is compressed or expanded to fit this width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FitText.Val))]
  public Twips? Width
  {
    get => GetProperty<Twips>(ref _width, GetBackstageObject()?.Val);
    set => SetProperty(ref _width, value);
  }
  private Twips? _width;
}