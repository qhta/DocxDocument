namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the PrintSettings Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.HeaderFooter</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PageMargins</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PageSetup</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.PrintSettings))]
[DataContract]
[XmlRoot("PrintSettings", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpace))]
public partial class PrintSettings : ModelElement<DXDC.PrintSettings>
{
  /// <summary>
  ///   Header and Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PrintSettings.HeaderFooter))]
  public HeaderFooter? HeaderFooter
  {
    get => GetProperty<HeaderFooter>(ref _HeaderFooter, GetBackstageObject()?.HeaderFooter);
    set => SetProperty(ref _HeaderFooter, value);
  }
  private HeaderFooter? _HeaderFooter;

  /// <summary>
  ///   Page Margins.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PrintSettings.PageMargins))]
  public PageMargins? PageMargins
  {
    get => GetProperty<PageMargins>(ref _PageMargins, GetBackstageObject()?.PageMargins);
    set => SetProperty(ref _PageMargins, value);
  }
  private PageMargins? _PageMargins;

  /// <summary>
  ///   Page Setup.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PrintSettings.PageSetup))]
  public PageSetup? PageSetup
  {
    get => GetProperty<PageSetup>(ref _PageSetup, GetBackstageObject()?.PageSetup);
    set => SetProperty(ref _PageSetup, value);
  }
  private PageSetup? _PageSetup;

  /// <summary>
  ///   Legacy Drawing for Headers and Footers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PrintSettings.LegacyDrawingHeaderFooter))]
  public RelationshipIdType? LegacyDrawingHeaderFooter
  {
    get => GetProperty<RelationshipIdType>(ref _LegacyDrawingHeaderFooter, GetBackstageObject()?.LegacyDrawingHeaderFooter);
    set => SetProperty(ref _LegacyDrawingHeaderFooter, value);
  }
  private RelationshipIdType? _LegacyDrawingHeaderFooter;
}
