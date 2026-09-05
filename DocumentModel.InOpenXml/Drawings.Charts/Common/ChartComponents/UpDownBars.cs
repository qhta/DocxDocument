namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the UpDownBars Class.
/// </summary>
[OpenXmlType(typeof(DXDC.UpDownBars))]
[DataContract]
[XmlRoot("UpDownBars", Namespace = "DocumentModel.Drawings.Charts")]
public partial class UpDownBars: ModelElement<DXDC.UpDownBars>
{
  /// <summary>
  ///   Gap Width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBars.GapWidth))]
  public UInt16? GapWidth
  {
    get => GetValueProperty<UInt16>(ref _GapWidth, GetBackstageElement()?.GapWidth);
    set => UpdateField(ref _GapWidth, value);
  }

  private UInt16? _GapWidth;

  /// <summary>
  ///   Up Bars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBars.UpBars))]
  public UpBars? UpBars
  {
    get => GetProperty<UpBars>(ref _UpBars, GetBackstageElement()?.UpBars);
    set => UpdateField(ref _UpBars, value);
  }

  private UpBars? _UpBars;

  /// <summary>
  ///   Down Bars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBars.DownBars))]
  public DownBars? DownBars
  {
    get => GetProperty<DownBars>(ref _DownBars, GetBackstageElement()?.DownBars);
    set => UpdateField(ref _DownBars, value);
  }

  private DownBars? _DownBars;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBars.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}