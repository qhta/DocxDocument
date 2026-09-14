namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageTab Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:tab.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.BackstageGroups</description></item>
/// <item><description>DocumentModel.CustomUI.SimpleGroups</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageGroups"/> <c>&lt;mso14:firstColumn&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.SimpleGroups"/> <c>&lt;mso14:secondColumn&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.BackstageTab))]
[DataContract]
[XmlRoot("BackstageTab", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(Backstage))]
public partial class BackstageTab: ModelElement<DXO10CUI.BackstageTab>
{
  /// <summary>
  /// Specifies the unique identifier of the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageObject()?.QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.IdMso))]
  public String? IdMso
  {
    get => GetProperty(ref _IdMso, GetBackstageObject()?.IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies a built-in tab after which this tab is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetProperty(ref _InsertAfterMso, GetBackstageObject()?.InsertAfterMso);
    set => SetProperty(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in tab before which this tab is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso, GetBackstageObject()?.InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified tab identifier after which this tab is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetProperty(ref _InsertAfterQualifiedId, GetBackstageObject()?.InsertAfterQulifiedId);
    set => SetProperty(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified tab identifier before which this tab is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetProperty(ref _InsertBeforeQualifiedId, GetBackstageObject()?.InsertBeforeQulifiedId);
    set => SetProperty(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the tab is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageObject()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the tab is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageObject()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label, GetBackstageObject()?.Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the tab label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageObject()?.GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the tab is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Visible))]
  public Boolean? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageObject()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the tab is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageObject()?.GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip, GetBackstageObject()?.Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetKeytip))]
  public String? GetKeytip
  {
    get => GetProperty(ref _GetKeytip, GetBackstageObject()?.GetKeytip);
    set => SetProperty(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies the title text shown in Backstage.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Title))]
  public String? Title
  {
    get => GetProperty(ref _Title, GetBackstageObject()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private String? _Title;

  /// <summary>
  /// Specifies the callback that returns the tab title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetTitle))]
  public String? GetTitle
  {
    get => GetProperty(ref _GetTitle, GetBackstageObject()?.GetTitle);
    set => SetProperty(ref _GetTitle, value);
  }
  private String? _GetTitle;

  /// <summary>
  /// Specifies the relative width percentage assigned to the first column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.ColumnWidthPercent))]
  public int? ColumnWidthPercent
  {
    get => GetProperty<int>(ref _ColumnWidthPercent, GetBackstageObject()?.ColumnWidthPercent);
    set => SetProperty(ref _ColumnWidthPercent, value);
  }
  private int? _ColumnWidthPercent;

  /// <summary>
  /// Specifies the minimum width of the first column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.FirstColumnMinWidth))]
  public int? FirstColumnMinWidth
  {
    get => GetProperty<int>(ref _FirstColumnMinWidth, GetBackstageObject()?.FirstColumnMinWidth);
    set => SetProperty(ref _FirstColumnMinWidth, value);
  }
  private int? _FirstColumnMinWidth;

  /// <summary>
  /// Specifies the maximum width of the first column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.FirstColumnMaxWidth))]
  public int? FirstColumnMaxWidth
  {
    get => GetProperty<int>(ref _FirstColumnMaxWidth, GetBackstageObject()?.FirstColumnMaxWidth);
    set => SetProperty(ref _FirstColumnMaxWidth, value);
  }
  private int? _FirstColumnMaxWidth;

  /// <summary>
  /// Specifies the minimum width of the second column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.SecondColumnMinWidth))]
  public int? SecondColumnMinWidth
  {
    get => GetProperty<int>(ref _SecondColumnMinWidth, GetBackstageObject()?.SecondColumnMinWidth);
    set => SetProperty(ref _SecondColumnMinWidth, value);
  }
  private int? _SecondColumnMinWidth;

  /// <summary>
  /// Specifies the maximum width of the second column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.SecondColumnMaxWidth))]
  public int? SecondColumnMaxWidth
  {
    get => GetProperty<int>(ref _SecondColumnMaxWidth, GetBackstageObject()?.SecondColumnMaxWidth);
    set => SetProperty(ref _SecondColumnMaxWidth, value);
  }
  private int? _SecondColumnMaxWidth;

  /// <summary>
  /// Specifies the content groups displayed in the first Backstage column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.BackstageGroups))]
  public BackstageGroups? BackstageGroups
  {
    get => GetProperty<BackstageGroups>(ref _BackstageGroups, GetBackstageObject()?.BackstageGroups);
    set => SetProperty(ref _BackstageGroups, value);
  }
  private BackstageGroups? _BackstageGroups;

  /// <summary>
  /// Specifies the content groups displayed in the second Backstage column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.SimpleGroups))]
  public SimpleGroups? SimpleGroups
  {
    get => GetProperty<SimpleGroups>(ref _SimpleGroups, GetBackstageObject()?.SimpleGroups);
    set => SetProperty(ref _SimpleGroups, value);
  }
  private SimpleGroups? _SimpleGroups;
}
