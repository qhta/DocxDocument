namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Layout.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ManualLayout</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Layout))]
[DataContract]
[XmlRoot("Layout", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataLabel))]
[ChildOf(typeof(DisplayUnitsLabel))]
[ChildOf(typeof(Legend))]
[ChildOf(typeof(PlotArea))]
[ChildOf(typeof(Title))]
[ChildOf(typeof(TrendlineLabel))]
public partial class Layout: ModelElement<DXDC.Layout>
{
  /// <summary>
  ///   Manual Layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Layout.ManualLayout))]
  public ManualLayout? ManualLayout
  {
    get => GetProperty<ManualLayout>(ref _ManualLayout, GetBackstageObject()?.ManualLayout);
    set => SetProperty(ref _ManualLayout, value);
  }
  private ManualLayout? _ManualLayout;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Layout.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
