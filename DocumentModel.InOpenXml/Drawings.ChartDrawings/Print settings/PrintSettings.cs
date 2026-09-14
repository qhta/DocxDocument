namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the PrintSettings Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.HeaderFooter</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.PageMargins</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.PageSetup</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.PrintSettings))]
[DataContract]
[XmlRoot("PrintSettings", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ChartSpace))]
public partial class PrintSettings: ModelElement<DXO16DCD.PrintSettings>
{
  /// <summary>
  /// Specifies the header footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PrintSettings.HeaderFooter))]
  public HeaderFooter? HeaderFooter
  {
    get => GetProperty<HeaderFooter>(ref _HeaderFooter, GetBackstageObject()?.HeaderFooter);
    set => SetProperty(ref _HeaderFooter, value);
  }
  private HeaderFooter? _HeaderFooter;

  /// <summary>
  /// Specifies the page margins.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PrintSettings.PageMargins))]
  public PageMargins? PageMargins
  {
    get => GetProperty<PageMargins>(ref _PageMargins, GetBackstageObject()?.PageMargins);
    set => SetProperty(ref _PageMargins, value);
  }
  private PageMargins? _PageMargins;

  /// <summary>
  /// Specifies the page setup.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PrintSettings.PageSetup))]
  public PageSetup? PageSetup
  {
    get => GetProperty<PageSetup>(ref _PageSetup, GetBackstageObject()?.PageSetup);
    set => SetProperty(ref _PageSetup, value);
  }
  private PageSetup? _PageSetup;
}
