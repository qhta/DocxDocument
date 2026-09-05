namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the TaskFormGroup Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:taskFormGroup.</para>
/// </summary>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.TaskFormGroupCategory"/> <c>&lt;mso14:category&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.TaskFormGroup))]
[DataContract]
[XmlRoot("TaskFormGroup", Namespace = "DocumentModel.CustomUI")]
public partial class TaskFormGroup : ModelElement<DXO10CUI.TaskFormGroup>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.Id))]
  public String? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.QualifiedId))]
  public String? QualifiedId
  {
    get => GetStringProperty(ref _QualifiedId, GetBackstageElement()?.QualifiedId);
    set => UpdateStringField(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.Tag))]
  public String? Tag
  {
    get => GetStringProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.IdMso))]
  public String? IdMso
  {
    get => GetStringProperty(ref _IdMso, GetBackstageElement()?.IdMso);
    set => UpdateStringField(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.Label))]
  public String? Label
  {
    get => GetStringProperty(ref _Label, GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.GetLabel))]
  public String? GetLabel
  {
    get => GetStringProperty(ref _GetLabel, GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.Visible))]
  public Boolean? Visible
  {
    get => GetValueProperty<bool>(ref _Visible, GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.GetVisible))]
  public String? GetVisible
  {
    get => GetStringProperty(ref _GetVisible, GetBackstageElement()?.GetVisible);
    set => UpdateStringField(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the helper text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.HelperText))]
  public String? HelperText
  {
    get => GetStringProperty(ref _HelperText, GetBackstageElement()?.HelperText);
    set => UpdateStringField(ref _HelperText, value);
  }
  private String? _HelperText;

  /// <summary>
  /// Specifies the callback that returns helper text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.GetHelperText))]
  public String? GetHelperText
  {
    get => GetStringProperty(ref _GetHelperText, GetBackstageElement()?.GetHelperText);
    set => UpdateStringField(ref _GetHelperText, value);
  }
  private String? _GetHelperText;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetValueProperty<bool>(ref _ShowLabel, GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.GetShowLabel))]
  public String? GetShowLabel
  {
    get => GetStringProperty(ref _GetShowLabel, GetBackstageElement()?.GetShowLabel);
    set => UpdateStringField(ref _GetShowLabel, value);
  }
  private String? _GetShowLabel;

  /// <summary>
  /// Specifies the allowed task sizes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.TaskFormGroup.AllowedTaskSizes))]
  public TaskSizesType? AllowedTaskSizes
  {
    get => GetValueProperty<TaskSizesType>(ref _AllowedTaskSizes, GetBackstageElement()?.AllowedTaskSizes);
    set => UpdateField(ref _AllowedTaskSizes, value);
  }
  private TaskSizesType? _AllowedTaskSizes;
}