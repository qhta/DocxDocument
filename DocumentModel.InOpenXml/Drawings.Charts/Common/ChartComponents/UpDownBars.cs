namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the UpDownBars Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DownBars</description></item>
/// <item><description>DocumentModel.Drawings.Charts.UpBars</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.UpDownBars))]
[DataContract]
[XmlRoot("UpDownBars", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(LineChart))]
[ChildOf(typeof(StockChart))]
public partial class UpDownBars: ModelElement<DXDC.UpDownBars>
{
  /// <summary>
  ///   Gap Width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBars.GapWidth))]
  public UInt16? GapWidth
  {
    get => GetProperty<UInt16>(ref _GapWidth, GetBackstageObject()?.GapWidth);
    set => SetProperty(ref _GapWidth, value);
  }
  private UInt16? _GapWidth;

  /// <summary>
  ///   Up Bars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBars.UpBars))]
  public UpBars? UpBars
  {
    get => GetProperty<UpBars>(ref _UpBars, GetBackstageObject()?.UpBars);
    set => SetProperty(ref _UpBars, value);
  }
  private UpBars? _UpBars;

  /// <summary>
  ///   Down Bars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBars.DownBars))]
  public DownBars? DownBars
  {
    get => GetProperty<DownBars>(ref _DownBars, GetBackstageObject()?.DownBars);
    set => SetProperty(ref _DownBars, value);
  }
  private DownBars? _DownBars;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBars.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
