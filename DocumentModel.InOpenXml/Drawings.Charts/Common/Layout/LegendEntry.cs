namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Legend Entry.
/// </summary>
[OpenXmlType(typeof(DXDC.LegendEntry))]
[DataContract]
[XmlRoot("LegendEntry", Namespace = "DocumentModel.Drawings.Charts")]
public partial class LegendEntry: ModelElement<DXDC.LegendEntry>
{
  /// <summary>
  ///   Index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LegendEntry.Index))]
  public UInt32? Index
  {
    get => _Index ??= GetValueProperty<uint>(GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value, nameof(Index));
  }

  private UInt32? _Index;

  /// <summary>
  /// Indicates whether the legend entry is deleted.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Delete))]
  public bool? Delete
  {
    get => GetElement<bool?, DXDC.Delete>(ref _Delete, GetBackstageElement());
    set => UpdateField(ref _Delete, value, nameof(Delete));
  }

  private bool? _Delete;

  /// <summary>
  /// Text properties for the legend entry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetElement<TextProperties, DXDC.TextProperties>(ref _TextProperties, GetBackstageElement());
    set => UpdateField(ref _TextProperties, value, nameof(TextProperties));
  }

  private TextProperties? _TextProperties;

  /// <summary>
  /// Extension list for the legend entry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}