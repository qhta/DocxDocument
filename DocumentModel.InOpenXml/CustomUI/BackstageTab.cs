namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageTab Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:tab.</para>
/// </summary>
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
public partial class BackstageTab: ModelElement<DXO10CUI.BackstageTab>
{
  /// <summary>
  /// Specifies the unique identifier of the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Id))]
  public String? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.QualifiedId))]
  public String? QualifiedId
  {
    get => GetStringProperty(ref _QualifiedId, GetBackstageElement()?.QualifiedId);
    set => UpdateStringField(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Tag))]
  public String? Tag
  {
    get => GetStringProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.IdMso))]
  public String? IdMso
  {
    get => GetStringProperty(ref _IdMso, GetBackstageElement()?.IdMso);
    set => UpdateStringField(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies a built-in tab after which this tab is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetStringProperty(ref _InsertAfterMso, GetBackstageElement()?.InsertAfterMso);
    set => UpdateStringField(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in tab before which this tab is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetStringProperty(ref _InsertBeforeMso, GetBackstageElement()?.InsertBeforeMso);
    set => UpdateStringField(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified tab identifier after which this tab is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetStringProperty(ref _InsertAfterQualifiedId, GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateStringField(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified tab identifier before which this tab is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetStringProperty(ref _InsertBeforeQualifiedId, GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateStringField(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the tab is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Enabled))]
  public Boolean? Enabled
  {
    get => GetValueProperty<bool>(ref _Enabled, GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the tab is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetEnabled))]
  public String? GetEnabled
  {
    get => GetStringProperty(ref _GetEnabled, GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Label))]
  public String? Label
  {
    get => GetStringProperty(ref _Label, GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the tab label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetLabel))]
  public String? GetLabel
  {
    get => GetStringProperty(ref _GetLabel, GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the tab is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Visible))]
  public Boolean? Visible
  {
    get => GetValueProperty<bool>(ref _Visible, GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the tab is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetVisible))]
  public String? GetVisible
  {
    get => GetStringProperty(ref _GetVisible, GetBackstageElement()?.GetVisible);
    set => UpdateStringField(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Keytip))]
  public String? Keytip
  {
    get => GetStringProperty(ref _Keytip, GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetKeytip))]
  public String? GetKeytip
  {
    get => GetStringProperty(ref _GetKeytip, GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies the title text shown in Backstage.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.Title))]
  public String? Title
  {
    get => GetStringProperty(ref _Title, GetBackstageElement()?.Title);
    set => UpdateStringField(ref _Title, value);
  }
  private String? _Title;

  /// <summary>
  /// Specifies the callback that returns the tab title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.GetTitle))]
  public String? GetTitle
  {
    get => GetStringProperty(ref _GetTitle, GetBackstageElement()?.GetTitle);
    set => UpdateStringField(ref _GetTitle, value);
  }
  private String? _GetTitle;

  /// <summary>
  /// Specifies the relative width percentage assigned to the first column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.ColumnWidthPercent))]
  public int? ColumnWidthPercent
  {
    get => GetValueProperty<int>(ref _ColumnWidthPercent, GetBackstageElement()?.ColumnWidthPercent);
    set => UpdateField(ref _ColumnWidthPercent, value);
  }
  private int? _ColumnWidthPercent;

  /// <summary>
  /// Specifies the minimum width of the first column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.FirstColumnMinWidth))]
  public int? FirstColumnMinWidth
  {
    get => GetValueProperty<int>(ref _FirstColumnMinWidth, GetBackstageElement()?.FirstColumnMinWidth);
    set => UpdateField(ref _FirstColumnMinWidth, value);
  }
  private int? _FirstColumnMinWidth;

  /// <summary>
  /// Specifies the maximum width of the first column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.FirstColumnMaxWidth))]
  public int? FirstColumnMaxWidth
  {
    get => GetValueProperty<int>(ref _FirstColumnMaxWidth, GetBackstageElement()?.FirstColumnMaxWidth);
    set => UpdateField(ref _FirstColumnMaxWidth, value);
  }
  private int? _FirstColumnMaxWidth;

  /// <summary>
  /// Specifies the minimum width of the second column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.SecondColumnMinWidth))]
  public int? SecondColumnMinWidth
  {
    get => GetValueProperty<int>(ref _SecondColumnMinWidth, GetBackstageElement()?.SecondColumnMinWidth);
    set => UpdateField(ref _SecondColumnMinWidth, value);
  }
  private int? _SecondColumnMinWidth;

  /// <summary>
  /// Specifies the maximum width of the second column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.SecondColumnMaxWidth))]
  public int? SecondColumnMaxWidth
  {
    get => GetValueProperty<int>(ref _SecondColumnMaxWidth, GetBackstageElement()?.SecondColumnMaxWidth);
    set => UpdateField(ref _SecondColumnMaxWidth, value);
  }
  private int? _SecondColumnMaxWidth;

  /// <summary>
  /// Specifies the content groups displayed in the first Backstage column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.BackstageGroups))]
  public BackstageGroups? BackstageGroups
  {
    get => GetProperty<BackstageGroups>(ref _BackstageGroups, GetBackstageElement()?.BackstageGroups);
    set => UpdateField(ref _BackstageGroups, value);
  }
  private BackstageGroups? _BackstageGroups;

  /// <summary>
  /// Specifies the content groups displayed in the second Backstage column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageTab.SimpleGroups))]
  public SimpleGroups? SimpleGroups
  {
    get => GetProperty<SimpleGroups>(ref _SimpleGroups, GetBackstageElement()?.SimpleGroups);
    set => UpdateField(ref _SimpleGroups, value);
  }
  private SimpleGroups? _SimpleGroups;
}