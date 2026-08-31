namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the PrintSettings Class.
/// </summary>
[OpenXmlType(typeof(DXDC.PrintSettings))]
[DataContract]
[XmlRoot("PrintSettings", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PrintSettings : ModelElement<DXDC.PrintSettings>
{
  /// <summary>
  ///   Header and Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PrintSettings.HeaderFooter))]
  public HeaderFooter? HeaderFooter { get => _HeaderFooter ??= (HeaderFooter?)GetProperty<HeaderFooter?>(GetBackstageElement()?.HeaderFooter); set => UpdateField(ref _HeaderFooter, value, nameof(HeaderFooter)); }
  private HeaderFooter? _HeaderFooter;

  /// <summary>
  ///   Page Margins.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PrintSettings.PageMargins))]
  public PageMargins? PageMargins { get => _PageMargins ??= (PageMargins?)GetProperty<PageMargins?>(GetBackstageElement()?.PageMargins); set => UpdateField(ref _PageMargins, value, nameof(PageMargins)); }
  private PageMargins? _PageMargins;

  /// <summary>
  ///   Page Setup.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PrintSettings.PageSetup))]
  public PageSetup? PageSetup { get => _PageSetup ??= (PageSetup?)GetProperty<PageSetup?>(GetBackstageElement()?.PageSetup); set => UpdateField(ref _PageSetup, value, nameof(PageSetup)); }
  private PageSetup? _PageSetup;

  /// <summary>
  ///   Legacy Drawing for Headers and Footers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PrintSettings.LegacyDrawingHeaderFooter))]
  public RelationshipIdType? LegacyDrawingHeaderFooter { get => _LegacyDrawingHeaderFooter ??= (RelationshipIdType?)GetProperty<RelationshipIdType?>(GetBackstageElement()?.LegacyDrawingHeaderFooter); set => UpdateField(ref _LegacyDrawingHeaderFooter, value, nameof(LegacyDrawingHeaderFooter)); }
  private RelationshipIdType? _LegacyDrawingHeaderFooter;
}