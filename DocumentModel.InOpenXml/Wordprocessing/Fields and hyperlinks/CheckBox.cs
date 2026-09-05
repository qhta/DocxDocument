namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the properties of a checkbox form field in a WordprocessingML document.
/// This class provides properties for form field size, automatic sizing, default state, and checked state, enabling advanced configuration and management of interactive checkbox fields within forms and documents.
/// </summary>
[OpenXmlType(typeof(DXW.CheckBox))]
[DataContract]
[XmlRoot("CheckBox", Namespace = "DocumentModel.Wordprocessing")]
public partial class CheckBox : ModelElement<DXW.CheckBox>
{
  /// <summary>
  /// Size of the checkbox form field, specified as a string value (e.g., in points or percent).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FormFieldSize))]
  public HPS? FormFieldSize 
  {
    get => GetElement<HPS?, DXW.FormFieldSize>(ref _FormFieldSize, GetBackstageElement());
    set => UpdateField(ref _FormFieldSize, value, nameof(FormFieldSize));
  }
  private HPS? _FormFieldSize;

  /// <summary>
  /// Indicates whether the checkbox form field should be automatically sized.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AutomaticallySizeFormField))]
  public bool? AutomaticallySizeFormField 
  {
    get => GetElement<bool?, DXW.AutomaticallySizeFormField>(ref _AutomaticallySizeFormField, GetBackstageElement());
    set => UpdateField(ref _AutomaticallySizeFormField, value, nameof(AutomaticallySizeFormField));
  }
  private bool? _AutomaticallySizeFormField;

  /// <summary>
  /// Default state of the checkbox form field when the form is loaded (checked or unchecked).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DefaultCheckBoxFormFieldState))]
  public bool? DefaultCheckBoxFormFieldState 
  {
    get => GetElement<bool?, DXW.DefaultCheckBoxFormFieldState>(ref _DefaultCheckBoxFormFieldState, GetBackstageElement());
    set => UpdateField(ref _DefaultCheckBoxFormFieldState, value, nameof(DefaultCheckBoxFormFieldState));
  }
  private bool? _DefaultCheckBoxFormFieldState;

  /// <summary>
  /// Indicates whether the checkbox is currently checked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Checked))]
  public bool? Checked 
  {
    get => GetElement<bool?, DXW.Checked>(ref _Checked, GetBackstageElement());
    set => UpdateField(ref _Checked, value, nameof(Checked));
  }
  private bool? _Checked;
}