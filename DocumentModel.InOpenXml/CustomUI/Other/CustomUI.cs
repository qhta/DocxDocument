namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the CustomUI Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:customUI.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.Backstage</description></item>
/// <item><description>DocumentModel.CustomUI.Commands</description></item>
/// <item><description>DocumentModel.CustomUI.ContextMenus</description></item>
/// <item><description>DocumentModel.CustomUI.Ribbon</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Backstage"/> <c>&lt;mso14:backstage&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Commands"/> <c>&lt;mso14:commands&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ContextMenus"/> <c>&lt;mso14:contextMenus&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Ribbon"/> <c>&lt;mso14:ribbon&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.CustomUI))]
[DataContract]
[XmlRoot("CustomUI", Namespace = "DocumentModel.CustomUI")]
public partial class CustomUI : ModelElement<DXO10CUI.CustomUI>
{
  /// <summary>
  /// Specifies the callback invoked when the custom UI is loaded.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.CustomUI.OnLoad))]
  public String? OnLoad
  {
    get => GetProperty(ref _OnLoad, GetBackstageObject()?.OnLoad);
    set => SetProperty(ref _OnLoad, value);
  }
  private String? _OnLoad;

  /// <summary>
  /// Specifies the callback that resolves custom images.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.CustomUI.LoadImage))]
  public String? LoadImage
  {
    get => GetProperty(ref _LoadImage, GetBackstageObject()?.LoadImage);
    set => SetProperty(ref _LoadImage, value);
  }
  private String? _LoadImage;

  /// <summary>
  /// Specifies the command definitions available in the custom UI.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.CustomUI.Commands))]
  public Commands? Commands
  {
    get => GetProperty<Commands>(ref _Commands, GetBackstageObject()?.Commands);
    set => SetProperty(ref _Commands, value);
  }
  private Commands? _Commands;

  /// <summary>
  /// Specifies the ribbon customization definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.CustomUI.Ribbon))]
  public Ribbon? Ribbon
  {
    get => GetProperty<Ribbon>(ref _Ribbon, GetBackstageObject()?.Ribbon);
    set => SetProperty(ref _Ribbon, value);
  }
  private Ribbon? _Ribbon;

  /// <summary>
  /// Specifies the Backstage customization definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.CustomUI.Backstage))]
  public Backstage? Backstage
  {
    get => GetProperty<Backstage>(ref _Backstage, GetBackstageObject()?.Backstage);
    set => SetProperty(ref _Backstage, value);
  }
  private Backstage? _Backstage;

  /// <summary>
  /// Specifies context menu customizations.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.CustomUI.ContextMenus))]
  public ContextMenus? ContextMenus
  {
    get => GetProperty<ContextMenus>(ref _ContextMenus, GetBackstageObject()?.ContextMenus);
    set => SetProperty(ref _ContextMenus, value);
  }
  private ContextMenus? _ContextMenus;

  /// <summary>
  /// Specifies the package part that stores ribbon and Backstage customizations.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.CustomUI.RibbonAndBackstageCustomizationsPart))]
  public DXPP.RibbonAndBackstageCustomizationsPart? RibbonAndBackstageCustomizationsPart
  {
    get => GetProperty<DXPP.RibbonAndBackstageCustomizationsPart>(ref _RibbonAndBackstageCustomizationsPart, GetBackstageObject()?.RibbonAndBackstageCustomizationsPart);
    set => SetProperty(ref _RibbonAndBackstageCustomizationsPart, value);
  }
  private DXPP.RibbonAndBackstageCustomizationsPart? _RibbonAndBackstageCustomizationsPart;
}
