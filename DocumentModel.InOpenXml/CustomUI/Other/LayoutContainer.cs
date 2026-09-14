namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the LayoutContainer Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:layoutContainer.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.BackstageCheckBox</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageComboBox</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageDropDown</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageEditBox</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageGroupButton</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageLabelControl</description></item>
/// <item><description>DocumentModel.CustomUI.GroupBox</description></item>
/// <item><description>DocumentModel.CustomUI.Hyperlink</description></item>
/// <item><description>DocumentModel.CustomUI.ImageControl</description></item>
/// <item><description>DocumentModel.CustomUI.LayoutContainer</description></item>
/// <item><description>DocumentModel.CustomUI.RadioGroup</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageCheckBox"/> <c>&lt;mso14:checkBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageComboBox"/> <c>&lt;mso14:comboBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageDropDown"/> <c>&lt;mso14:dropDown&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageEditBox"/> <c>&lt;mso14:editBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageGroupButton"/> <c>&lt;mso14:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageLabelControl"/> <c>&lt;mso14:labelControl&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.GroupBox"/> <c>&lt;mso14:groupBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Hyperlink"/> <c>&lt;mso14:hyperlink&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ImageControl"/> <c>&lt;mso14:imageControl&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.LayoutContainer"/> <c>&lt;mso14:layoutContainer&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.RadioGroup"/> <c>&lt;mso14:radioGroup&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.LayoutContainer))]
[DataContract]
[XmlRoot("LayoutContainer", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(BottomItemsGroupControls))]
[ChildOf(typeof(GroupBox))]
[ChildOf(typeof(LayoutContainer))]
[ChildOf(typeof(TopItemsGroupControls))]
public partial class LayoutContainer : ModelElement<DXO10CUI.LayoutContainer>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.LayoutContainer.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.LayoutContainer.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageObject()?.QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.LayoutContainer.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the alignment setting for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.LayoutContainer.Align))]
  public Expand? Align
  {
    get => GetProperty<Expand>(ref _Align, GetBackstageObject()?.Align);
    set => SetProperty(ref _Align, value);
  }
  private Expand? _Align;

  /// <summary>
  /// Specifies the expansion position in the layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.LayoutContainer.Expand))]
  public Expand? Expand
  {
    get => GetProperty<Expand>(ref _Expand, GetBackstageObject()?.Expand);
    set => SetProperty(ref _Expand, value);
  }
  private Expand? _Expand;

  /// <summary>
  /// Specifies how child controls are arranged.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.LayoutContainer.LayoutChildren))]
  public LayoutChildren? LayoutChildren
  {
    get => GetProperty<LayoutChildren>(ref _LayoutChildren, GetBackstageObject()?.LayoutChildren);
    set => SetProperty(ref _LayoutChildren, value);
  }
  private LayoutChildren? _LayoutChildren;
}
