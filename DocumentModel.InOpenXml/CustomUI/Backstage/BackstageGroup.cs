namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageGroup Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:group.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.BottomItemsGroupControls</description></item>
/// <item><description>DocumentModel.CustomUI.PrimaryItem</description></item>
/// <item><description>DocumentModel.CustomUI.TopItemsGroupControls</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.TopItemsGroupControls"/> <c>&lt;mso14:topItems&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BottomItemsGroupControls"/> <c>&lt;mso14:bottomItems&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.PrimaryItem"/> <c>&lt;mso14:primaryItem&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.BackstageGroup))]
[DataContract]
[XmlRoot("BackstageGroup", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(BackstageGroups))]
[ChildOf(typeof(SimpleGroups))]
[ChildOf(typeof(TaskFormGroupTask))]
public partial class BackstageGroup : ModelElement<DXO10CUI.BackstageGroup>
{
  /// <summary>
  /// Specifies the unique identifier of the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageObject()?.QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.IdMso))]
  public String? IdMso
  {
    get => GetProperty(ref _IdMso, GetBackstageObject()?.IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies a built-in control after which this group is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetProperty(ref _InsertAfterMso, GetBackstageObject()?.InsertAfterMso);
    set => SetProperty(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this group is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso, GetBackstageObject()?.InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this group is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetProperty(ref _InsertAfterQualifiedId, GetBackstageObject()?.InsertAfterQulifiedId);
    set => SetProperty(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this group is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetProperty(ref _InsertBeforeQualifiedId, GetBackstageObject()?.InsertBeforeQulifiedId);
    set => SetProperty(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies the display label of the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label, GetBackstageObject()?.Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the group label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageObject()?.GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the group is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.Visible))]
  public Boolean? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageObject()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the group is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageObject()?.GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the visual style applied to the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.Style))]
  public GroupStyle? Style
  {
    get => GetProperty<GroupStyle>(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private GroupStyle? _Style;

  /// <summary>
  /// Specifies the callback that returns the group style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.GetStyle))]
  public String? GetStyle
  {
    get => GetProperty(ref _GetStyle, GetBackstageObject()?.GetStyle);
    set => SetProperty(ref _GetStyle, value);
  }
  private String? _GetStyle;

  /// <summary>
  /// Specifies helper text associated with the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.HelperText))]
  public String? HelperText
  {
    get => GetProperty(ref _HelperText, GetBackstageObject()?.HelperText);
    set => SetProperty(ref _HelperText, value);
  }
  private String? _HelperText;

  /// <summary>
  /// Specifies the callback that returns helper text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.GetHelperText))]
  public String? GetHelperText
  {
    get => GetProperty(ref _GetHelperText, GetBackstageObject()?.GetHelperText);
    set => SetProperty(ref _GetHelperText, value);
  }
  private String? _GetHelperText;

  /// <summary>
  /// Specifies whether the group label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetProperty<bool>(ref _ShowLabel, GetBackstageObject()?.ShowLabel);
    set => SetProperty(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroup.GetShowLabel))]
  public String? GetShowLabel
  {
    get => GetProperty(ref _GetShowLabel, GetBackstageObject()?.GetShowLabel);
    set => SetProperty(ref _GetShowLabel, value);
  }
  private String? _GetShowLabel;
}
