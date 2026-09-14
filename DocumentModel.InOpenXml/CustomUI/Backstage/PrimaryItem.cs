namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the PrimaryItem Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:primaryItem.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.BackstagePrimaryMenu</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageRegularButton</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstagePrimaryMenu"/> <c>&lt;mso14:menu&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageRegularButton"/> <c>&lt;mso14:button&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.PrimaryItem))]
[DataContract]
[XmlRoot("PrimaryItem", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(BackstageGroup))]
public partial class PrimaryItem : ModelElement<DXO10CUI.PrimaryItem>
{
  /// <summary>
  /// Specifies the backstage regular button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.PrimaryItem.BackstageRegularButton))]
  public BackstageRegularButton? BackstageRegularButton
  {
    get => GetProperty<BackstageRegularButton>(ref _BackstageRegularButton, GetBackstageObject()?.BackstageRegularButton);
    set => SetProperty(ref _BackstageRegularButton, value);
  }
  private BackstageRegularButton? _BackstageRegularButton;

  /// <summary>
  /// Specifies the backstage primary menu.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.PrimaryItem.BackstagePrimaryMenu))]
  public BackstagePrimaryMenu? BackstagePrimaryMenu
  {
    get => GetProperty<BackstagePrimaryMenu>(ref _BackstagePrimaryMenu, GetBackstageObject()?.BackstagePrimaryMenu);
    set => SetProperty(ref _BackstagePrimaryMenu, value);
  }
  private BackstagePrimaryMenu? _BackstagePrimaryMenu;
}
