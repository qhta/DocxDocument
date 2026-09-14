namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the Ribbon Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:ribbon.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.ContextualTabs</description></item>
/// <item><description>DocumentModel.CustomUI.QuickAccessToolbar</description></item>
/// <item><description>DocumentModel.CustomUI.Tabs</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ContextualTabs"/> <c>&lt;mso14:contextualTabs&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.QuickAccessToolbar"/> <c>&lt;mso14:qat&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Tabs"/> <c>&lt;mso14:tabs&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.Ribbon))]
[DataContract]
[XmlRoot("Ribbon", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(CustomUI))]
public partial class Ribbon: ModelElement<DXO10CUI.Ribbon>
{
  /// <summary>
  /// Specifies the start from scratch.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Ribbon.StartFromScratch))]
  public Boolean? StartFromScratch
  {
    get => GetProperty<bool>(ref _StartFromScratch, GetBackstageObject()?.StartFromScratch);
    set => SetProperty(ref _StartFromScratch, value);
  }
  private Boolean? _StartFromScratch;

  /// <summary>
  /// Specifies the quick access toolbar.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Ribbon.QuickAccessToolbar))]
  public QuickAccessToolbar? QuickAccessToolbar
  {
    get => GetProperty<QuickAccessToolbar>(ref _QuickAccessToolbar, GetBackstageObject()?.QuickAccessToolbar);
    set => SetProperty(ref _QuickAccessToolbar, value);
  }
  private QuickAccessToolbar? _QuickAccessToolbar;

  /// <summary>
  /// Specifies the tabs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Ribbon.Tabs))]
  public Tabs? Tabs
  {
    get => GetProperty<Tabs>(ref _Tabs, GetBackstageObject()?.Tabs);
    set => SetProperty(ref _Tabs, value);
  }
  private Tabs? _Tabs;

  /// <summary>
  /// Specifies the contextual tabs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Ribbon.ContextualTabs))]
  public ContextualTabs? ContextualTabs
  {
    get => GetProperty<ContextualTabs>(ref _ContextualTabs, GetBackstageObject()?.ContextualTabs);
    set => SetProperty(ref _ContextualTabs, value);
  }
  private ContextualTabs? _ContextualTabs;
}
