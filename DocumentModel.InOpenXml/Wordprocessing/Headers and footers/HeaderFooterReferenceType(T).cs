namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a reference to a section header or footer in a WordprocessingML document.
/// This class extends <see cref = "IParagraphContent"/> and <see cref = "ISectionPropertiesContent"/>, providing properties for the type of header or footer and the relationship ID to the part where it is defined. Enables advanced management and referencing of headers and footers for different sections and page types.
/// </summary>
public abstract partial class HeaderFooterReferenceType<T> : ModelElement<T>, IParagraphContent, ISectionPropertiesContent where T : DX.OpenXmlElement
{
  /// <summary>
  /// Specifies which header or footer (even, default, first) is referred to by this reference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(HeaderReference.Type))]
  public HeaderFooterType? Type
  {
    get => GetProperty(ref _Type, GetBackstageElement(),"Type");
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
    get => GetProperty(ref _Id, GetBackstageElement(),"Id");
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;
}