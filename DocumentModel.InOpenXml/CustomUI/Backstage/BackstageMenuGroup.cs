namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageMenuGroup Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:menuGroup.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.BackstageMenuButton</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageMenuCheckBox</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageMenuToggleButton</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageSubMenu</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageMenuButton"/> <c>&lt;mso14:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageMenuCheckBox"/> <c>&lt;mso14:checkBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageMenuToggleButton"/> <c>&lt;mso14:toggleButton&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageSubMenu"/> <c>&lt;mso14:menu&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.BackstageMenuGroup))]
[DataContract]
[XmlRoot("BackstageMenuGroup", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(BackstagePrimaryMenu))]
[ChildOf(typeof(BackstageSubMenu))]
public partial class BackstageMenuGroup: ModelElement<DXO10CUI.BackstageMenuGroup>
{
  /// <summary>
  /// Specifies the unique identifier of the menu group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuGroup.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the menu group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuGroup.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageObject()?.QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the menu group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuGroup.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the display label of the menu group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuGroup.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label, GetBackstageObject()?.Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the menu group label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuGroup.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageObject()?.GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies the item size mode used for child controls in the menu group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuGroup.ItemSize))]
  public ItemSize? ItemSize
  {
    get => GetProperty<ItemSize>(ref _ItemSize, GetBackstageObject()?.ItemSize);
    set => SetProperty(ref _ItemSize, value);
  }
  private ItemSize? _ItemSize;
}
