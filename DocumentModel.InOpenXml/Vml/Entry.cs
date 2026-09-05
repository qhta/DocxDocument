namespace DocumentModel.Vml;

/// <summary>
///   Regroup Entry.
/// </summary>
[OpenXmlType(typeof(DXVO.Entry))]
[DataContract]
[XmlRoot("Entry", Namespace = "DocumentModel.Vml")]
public partial class Entry: ModelElement<DXVO.Entry>
{
  /// <summary>
  ///   New Group ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Entry.New))]
  public Int32? New
  {
    get => GetValueProperty<int>(ref _New, GetBackstageElement()?.New);
    set => UpdateField(ref _New, value);
  }

  private Int32? _New;

  /// <summary>
  ///   Old Group ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Entry.Old))]
  public Int32? Old
  {
    get => GetValueProperty<int>(ref _Old, GetBackstageElement()?.Old);
    set => UpdateField(ref _Old, value);
  }

  private Int32? _Old;
}