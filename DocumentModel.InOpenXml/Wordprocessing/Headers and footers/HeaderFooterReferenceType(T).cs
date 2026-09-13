namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a reference to a section header or footer in a WordprocessingML document.
/// </summary>
public abstract partial class HeaderFooterReferenceType<T> : ModelElement<T>, IChildItem<Paragraph>, ISectionPropertiesContent where T : DX.OpenXmlElement
{
  /// <summary>
  /// Specifies which header or footer (even, default, first) is referred to by this reference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(HeaderReference.Type))]
  public HeaderFooterType? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject(),"Type");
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
    get => GetProperty(ref _Id, GetBackstageObject(),"Id");
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;
}