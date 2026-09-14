namespace DocumentModel.Vml;

/// <summary>
///   Regroup Entry.
/// </summary>
[OpenXmlType(typeof(DXVO.Entry))]
[DataContract]
[XmlRoot("Entry", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(RegroupTable))]
public partial class Entry: ModelElement<DXVO.Entry>
{
  /// <summary>
  ///   New Group ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Entry.New))]
  public Int32? New
  {
    get => GetProperty<int>(ref _New, GetBackstageObject()?.New);
    set => SetProperty(ref _New, value);
  }
  private Int32? _New;

  /// <summary>
  ///   Old Group ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Entry.Old))]
  public Int32? Old
  {
    get => GetProperty<int>(ref _Old, GetBackstageObject()?.Old);
    set => SetProperty(ref _Old, value);
  }
  private Int32? _Old;
}