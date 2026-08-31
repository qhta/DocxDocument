namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the TaskGroup Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:taskGroup.</para>
/// </summary>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.TaskGroupCategory"/> <c>&lt;mso14:category&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.TaskGroup))]
[DataContract]
[XmlRoot("TaskGroup", Namespace = "DocumentModel.CustomUI")]
public partial class TaskGroup: ModelElement<DXO10CUI.TaskGroup>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.Id))]
  public String? Id
  {
    get => _Id ??= (String?)GetProperty<String?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.QualifiedId))]
  public String? QualifiedId
  {
    get => _QualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.QualifiedId);
    set => UpdateField(ref _QualifiedId, value, nameof(QualifiedId));
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.Tag))]
  public String? Tag
  {
    get => _Tag ??= (String?)GetProperty<String?>(GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.IdMso))]
  public String? IdMso
  {
    get => _IdMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.IdMso);
    set => UpdateField(ref _IdMso, value, nameof(IdMso));
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => _InsertAfterMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertAfterMso);
    set => UpdateField(ref _InsertAfterMso, value, nameof(InsertAfterMso));
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => _InsertBeforeMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertBeforeMso);
    set => UpdateField(ref _InsertBeforeMso, value, nameof(InsertBeforeMso));
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => _InsertAfterQualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateField(ref _InsertAfterQualifiedId, value, nameof(InsertAfterQualifiedId));
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => _InsertBeforeQualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateField(ref _InsertBeforeQualifiedId, value, nameof(InsertBeforeQualifiedId));
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.Label))]
  public String? Label
  {
    get => _Label ??= (String?)GetProperty<String?>(GetBackstageElement()?.Label);
    set => UpdateField(ref _Label, value, nameof(Label));
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetLabel);
    set => UpdateField(ref _GetLabel, value, nameof(GetLabel));
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.Visible))]
  public Boolean? Visible
  {
    get => _Visible ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value, nameof(Visible));
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.GetVisible))]
  public String? GetVisible
  {
    get => _GetVisible ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetVisible);
    set => UpdateField(ref _GetVisible, value, nameof(GetVisible));
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the helper text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.HelperText))]
  public String? HelperText
  {
    get => _HelperText ??= (String?)GetProperty<String?>(GetBackstageElement()?.HelperText);
    set => UpdateField(ref _HelperText, value, nameof(HelperText));
  }
  private String? _HelperText;

  /// <summary>
  /// Specifies the callback that returns helper text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.GetHelperText))]
  public String? GetHelperText
  {
    get => _GetHelperText ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetHelperText);
    set => UpdateField(ref _GetHelperText, value, nameof(GetHelperText));
  }
  private String? _GetHelperText;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => _ShowLabel ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value, nameof(ShowLabel));
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.GetShowLabel))]
  public String? GetShowLabel
  {
    get => _GetShowLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetShowLabel);
    set => UpdateField(ref _GetShowLabel, value, nameof(GetShowLabel));
  }
  private String? _GetShowLabel;

  /// <summary>
  /// Specifies the allowed task sizes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskGroup.AllowedTaskSizes))]
  public TaskSizesType? AllowedTaskSizes
  {
    get => _AllowedTaskSizes ??= (TaskSizesType?)GetProperty<TaskSizesType?>(GetBackstageElement()?.AllowedTaskSizes);
    set => UpdateField(ref _AllowedTaskSizes, value, nameof(AllowedTaskSizes));
  }
  private TaskSizesType? _AllowedTaskSizes;
}