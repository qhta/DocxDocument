namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the properties of a form field in a WordprocessingML document.
/// This class provides properties for form field name, enabled state, calculation behavior, macros, help and status text, and specific form field types (checkbox, drop-down list, text input), enabling advanced configuration and management of interactive form fields within documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.CheckBox</description></item>
/// <item><description>DocumentModel.Wordprocessing.DropDownListFormField</description></item>
/// <item><description>DocumentModel.Wordprocessing.HelpText</description></item>
/// <item><description>DocumentModel.Wordprocessing.StatusText</description></item>
/// <item><description>DocumentModel.Wordprocessing.TextInput</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.FormFieldData))]
[DataContract]
[XmlRoot("FormFieldData", Namespace = "DocumentModel.Wordprocessing")]
[DirectAccess(true)]
[ChildOf(typeof(FieldChar))]
public partial class FormFieldData : ModelElement<DXW.FormFieldData>
{
  /// <summary>
  /// Name of the form field, used for identification and referencing within the document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FormFieldName))]
  public string? FormFieldName
  {
    get => GetElement<string?, DXW.FormFieldName>(ref _FormFieldName, GetBackstageObject());
    set => SetProperty(ref _FormFieldName, value);
  }
  private string? _FormFieldName;

  /// <summary>
  /// Indicates whether the form field is enabled for user interaction.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Enabled))]
  public bool? Enabled
  {
    get => GetElement<bool?, DXW.Enabled>(ref _Enabled, GetBackstageObject());
    set => SetProperty(ref _Enabled, value);
  }
  private bool? _Enabled;

  /// <summary>
  /// Indicates whether calculations should be performed when exiting the form field.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.CalculateOnExit))]
  public bool? CalculateOnExit
  {
    get => GetElement<bool?, DXW.CalculateOnExit>(ref _CalculateOnExit, GetBackstageObject());
    set => SetProperty(ref _CalculateOnExit, value);
  }
  private bool? _CalculateOnExit;

  /// <summary>
  /// Macro to run when entering the form field.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.EntryMacro))]
  public string? EntryMacro
  {
    get => GetElement<string?, DXW.EntryMacro>(ref _EntryMacro, GetBackstageObject());
    set => SetProperty(ref _EntryMacro, value);
  }
  private string? _EntryMacro;

  /// <summary>
  /// Macro to run when exiting the form field.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ExitMacro))]
  public string? ExitMacro
  {
    get => GetElement<string?, DXW.ExitMacro>(ref _ExitMacro, GetBackstageObject());
    set => SetProperty(ref _ExitMacro, value);
  }
  private string? _ExitMacro;

  /// <summary>
  /// Help text associated with the form field, providing guidance to users.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.HelpText))]
  public HelpText? HelpText
  {
    get => GetElement<HelpText?, DXW.HelpText>(ref _HelpText, GetBackstageObject());
    set => SetProperty(ref _HelpText, value);
  }
  private HelpText? _HelpText;

  /// <summary>
  /// Status text associated with the form field, displayed in the status bar or tooltip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.StatusText))]
  public StatusText? StatusText
  {
    get => GetElement<StatusText?, DXW.StatusText>(ref _StatusText, GetBackstageObject());
    set => SetProperty(ref _StatusText, value);
  }
  private StatusText? _StatusText;

  /// <summary>
  /// Checkbox form field properties, if the form field is a checkbox.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.CheckBox))]
  public CheckBox? CheckBox
  {
    get => GetElement<CheckBox?, DXW.CheckBox>(ref _CheckBox, GetBackstageObject());
    set => SetProperty(ref _CheckBox, value);
  }
  private CheckBox? _CheckBox;

  /// <summary>
  /// Drop-down list form field properties, if the form field is a drop-down list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DropDownListFormField))]
  public DropDownListFormField? DropDownListFormField
  {
    get => GetElement<DropDownListFormField?, DXW.DropDownListFormField>(ref _DropDownListFormField, GetBackstageObject());
    set => SetProperty(ref _DropDownListFormField, value);
  }
  private DropDownListFormField? _DropDownListFormField;

  ///// <summary>
  ///// Text input form field properties, if the form field is a text input.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXW.TextInput))]
  //public TextInput? TextInput 
  //{
  //  get => _TextInput ??= GetElement<TextInput?, DXW.TextInput>(_openXmlElement);
  //  set => SetProperty(ref _TextInput, value);
  //}
  //private TextInput? _TextInput;
}
