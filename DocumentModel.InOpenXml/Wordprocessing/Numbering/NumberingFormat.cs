namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the numbering format for a numbering definition in a WordprocessingML document.
/// This class provides properties for specifying the standard numbering format type and a custom number format using XSLT syntax, enabling advanced customization of list and outline numbering styles.
/// </summary>
[OpenXmlType(typeof(DXW.NumberingFormat))]
[DataContract]
[XmlRoot("NumberingFormat", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(EndnoteDocumentWideProperties))]
[ChildOf(typeof(EndnoteProperties))]
[ChildOf(typeof(FootnoteDocumentWideProperties))]
[ChildOf(typeof(FootnoteProperties))]
[ChildOf(typeof(NumberingLevel))]
public partial class NumberingFormat: ModelElement<DXW.NumberingFormat>
{
  /// <summary>
  /// Standard numbering format type, specifying the built-in numbering style (e.g., decimal, roman, bullet).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.NumberingFormat.Val))]
  public NumberFormat? Type
  {
    get => GetProperty<NumberFormat>(ref _Type, GetBackstageObject()?.Val);
    set => SetProperty(ref _Type, value);
  }
  private NumberFormat? _Type;

  /// <summary>
  /// Custom number format using XSLT format attribute syntax. This format is used for all numbering in the parent object (e.g., Katakana numbering).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.NumberingFormat.Format))]
  public string? Custom
  {
    get => GetProperty(ref _Custom, GetBackstageObject()?.Format);
    set => SetProperty(ref _Custom, value);
  }
  private string? _Custom;
}