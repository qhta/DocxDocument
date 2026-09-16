namespace DocumentModel.Wordprocessing;

/// <summary>
///  Abstract base class for markup elements in a WordprocessingML document.
/// </summary>
/// <typeparam name="T1"></typeparam>
[DirectAccess]
public abstract partial class MarkupElement<T1> : ModelElement<T1>, IMarkupElement where T1 : DX.OpenXmlElement
{
  /// <summary>
  ///  Unique identifier for the markup, used to track changes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Id")]
  public int? Id
  {
    get => GetProperty<int>(ref _Id, GetBackstageObject(), "Id");
    set => SetProperty(ref _Id, value);
  }
  private int? _Id;

}