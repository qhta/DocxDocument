using System.Runtime.Serialization.DataContracts;

namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a reference to a footnote within a WordprocessingML document.
/// </summary>
/// <remarks>A FootnoteReference element is used to indicate the presence of a footnote at a specific location in
/// the document content. It links the main document text to the corresponding footnote entry, allowing applications to
/// display or process footnotes appropriately. This element is typically used when parsing or generating
/// WordprocessingML documents that include footnotes.</remarks>
[OpenXmlType(typeof(DXW.FootnoteEndnoteReferenceType))]
public abstract class FootnoteEndnoteReference<OpenXmlType>: ModelElement<OpenXmlType> where OpenXmlType : DXW.FootnoteEndnoteReferenceType
{

  /// <summary>
  /// <para>Represents the following attribute in the schema: w:id</para>
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteEndnoteReferenceType.Id))]
  public int? Id
  {
    get => _Id ??= (int?)GetProperty<int?>(GetBackstageElement(), "Id");
    set => UpdateField(ref _Id, value, nameof(Id));
  }
  private int? _Id;

  /// <summary>
  /// <para>Suppress Footnote Reference Mark</para>
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteEndnoteReferenceType.CustomMarkFollows))]
  public bool? CustomMarkFollows
  {
    get => _CustomMarkFollows ??= (bool?)GetProperty<bool?>(GetBackstageElement(), "CustomMarkFollows");
    set => UpdateField(ref _CustomMarkFollows, value, nameof(CustomMarkFollows));
  }
  private bool? _CustomMarkFollows;

}