namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a reference type for footnote or endnote separator elements in a WordprocessingML document.
///   This class provides a property for the footnote or endnote ID, enabling advanced management and referencing of separator elements for visual separation and formatting of footnote and endnote content.
/// </summary>
[OpenXmlType(typeof(DXW.FootnoteEndnoteSeparatorReferenceType))]
public abstract partial class FootnoteEndnoteSeparatorReferenceType<T> : ModelElement<T>
  where T : DXW.FootnoteEndnoteSeparatorReferenceType
{
  /// <summary>
  /// Default constructor needed by XmlSerializer
  /// </summary>
  protected FootnoteEndnoteSeparatorReferenceType() { }

  /// <summary>
  ///   Identifier for the footnote or endnote associated with this separator reference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteEndnoteSeparatorReferenceType.Id))]
  public Int32? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private Int32? _Id;
}