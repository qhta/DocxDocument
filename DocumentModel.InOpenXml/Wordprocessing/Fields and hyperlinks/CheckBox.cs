namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the properties of a checkbox form field in a WordprocessingML document.
/// This class provides properties for form field size, automatic sizing, default state, and checked state, enabling advanced configuration and management of interactive checkbox fields within forms and documents.
/// </summary>
[OpenXmlType(typeof(DXW.CheckBox))]
[DataContract]
[XmlRoot("CheckBox", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(FormFieldData))]
public partial class CheckBox : ModelElement<DXW.CheckBox>
{
  /// <summary>
  /// Size of the checkbox form field, specified as a string value (e.g., in points or percent).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FormFieldSize))]
  public HPS? FormFieldSize 
  {
    get => GetElement<HPS?, DXW.FormFieldSize>(ref _FormFieldSize, GetBackstageObject());
    set => SetProperty(ref _FormFieldSize, value);
  }
  private HPS? _FormFieldSize;

  /// <summary>
  /// Indicates whether the checkbox form field should be automatically sized.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AutomaticallySizeFormField))]
  public bool? AutomaticallySizeFormField 
  {
    get => GetElement<bool?, DXW.AutomaticallySizeFormField>(ref _AutomaticallySizeFormField, GetBackstageObject());
    set => SetProperty(ref _AutomaticallySizeFormField, value);
  }
  private bool? _AutomaticallySizeFormField;

  /// <summary>
  /// Default state of the checkbox form field when the form is loaded (checked or unchecked).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DefaultCheckBoxFormFieldState))]
  public bool? DefaultCheckBoxFormFieldState 
  {
    get => GetElement<bool?, DXW.DefaultCheckBoxFormFieldState>(ref _DefaultCheckBoxFormFieldState, GetBackstageObject());
    set => SetProperty(ref _DefaultCheckBoxFormFieldState, value);
  }
  private bool? _DefaultCheckBoxFormFieldState;

  /// <summary>
  /// Indicates whether the checkbox is currently checked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Checked))]
  public bool? Checked 
  {
    get => GetElement<bool?, DXW.Checked>(ref _Checked, GetBackstageObject());
    set => SetProperty(ref _Checked, value);
  }
  private bool? _Checked;
}