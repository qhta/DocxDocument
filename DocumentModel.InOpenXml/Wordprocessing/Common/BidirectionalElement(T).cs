namespace DocumentModel.Wordprocessing;
/// <summary>
/// Defines an abstract bidirectional element for WordprocessingML documents.
/// </summary>
public abstract partial class BidirectionalElement<T> : ModelElement<T>, //IElementCollection<IBidirectionalContent>,
 IChildItem<Paragraph>, ISdtRunContent where T : DX.OpenXmlElement
{
  /// <summary>
  /// Specifies the text direction (left-to-right or right-to-left) for the bidirectional element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Val")]
  public Direction? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject(), "Val");
    set => SetProperty(ref _Type, value);
  }
  private Direction? _Type;
}