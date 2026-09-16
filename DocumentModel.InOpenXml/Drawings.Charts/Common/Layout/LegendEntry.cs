namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Legend Entry.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.LegendEntry))]
[DataContract]
[XmlRoot("LegendEntry", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Legend))]
public partial class LegendEntry: ModelElement<DXDC.LegendEntry>
{
  /// <summary>
  ///   Index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LegendEntry.Index))]
  public UInt32? Index
  {
    get => GetProperty(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  /// Indicates whether the legend entry is deleted.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Delete))]
  public bool? Delete
  {
    get => GetElement(ref _Delete, GetBackstageObject(), typeof(DXDC.Delete));
    set => SetProperty(ref _Delete, value);
  }
  private bool? _Delete;

  /// <summary>
  /// Text properties for the legend entry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetElement(ref _TextProperties, GetBackstageObject(), typeof(DXDC.TextProperties));
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;

  /// <summary>
  /// Extension list for the legend entry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXDC.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}

