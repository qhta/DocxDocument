namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a reference to a section header or footer in a WordprocessingML document.
/// </summary>
[KnownType(typeof(HeaderReference))]
[KnownType(typeof(FooterReference))]
[OpenXmlType(typeof(DXW.HeaderFooterReferenceType))]
public abstract partial class HeaderFooterReference : ModelElement, IChildItem<Paragraph>, ISectionPropertiesContent
{
  /// <summary>
  ///  Gets the specific OpenXml element type associated with this fill formatting instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  protected abstract Type OpenXmlElementType { get; }

  /// <summary>
  /// Specifies which header or footer (even, default, first) is referred to by this reference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(HeaderReference.Type))]
  public HeaderFooterType? Type
  {
    get => GetProperty(ref _Type);
    set => SetProperty(ref _Type, value);
  }
  private HeaderFooterType? _Type;

  /// <summary>
  /// Relationship ID to the part where the header or footer is defined.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(HeaderReference.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;
}