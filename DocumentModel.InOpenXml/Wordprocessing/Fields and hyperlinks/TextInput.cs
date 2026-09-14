namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties of a text box form field in a WordprocessingML document.
/// This class provides properties for the form field type, default value, maximum length, and formatting, enabling advanced configuration and management of interactive text input fields within forms and documents.
/// </summary>
[OpenXmlType(typeof(DXW.TextInput))]
[DataContract]
[XmlRoot("TextInput", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(FormFieldData))]
public partial class TextInput: ModelElement<DXW.TextInput>
{
  /// <summary>
  /// Type of the text box form field, specifying the kind of input allowed (e.g., regular text, number, date).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TextInput.TextBoxFormFieldType))]
  public TextBoxFormField? TextBoxFormFieldType
  {
    get => GetProperty<TextBoxFormField>(ref _TextBoxFormFieldType, GetBackstageObject()?.TextBoxFormFieldType);
    set => SetProperty(ref _TextBoxFormFieldType, value);
  }
  private TextBoxFormField? _TextBoxFormFieldType;

  /// <summary>
  /// Default string value for the text box form field, displayed when the form is loaded.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TextInput.DefaultTextBoxFormFieldString))]
  public string? DefaultTextBoxFormFieldString
  {
    get => GetProperty(ref _DefaultTextBoxFormFieldString, GetBackstageObject()?.DefaultTextBoxFormFieldString);
    set => SetProperty(ref _DefaultTextBoxFormFieldString, value);
  }
  private string? _DefaultTextBoxFormFieldString;

  /// <summary>
  /// Maximum length of input allowed in the text box form field.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TextInput.MaxLength))]
  public Int16? MaxLength
  {
    get => GetProperty<Int16>(ref _MaxLength, GetBackstageObject()?.MaxLength);
    set => SetProperty(ref _MaxLength, value);
  }
  private Int16? _MaxLength;

  /// <summary>
  /// Formatting string for the text box form field, specifying input or display formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TextInput.Format))]
  public string? Format
  {
    get => GetProperty(ref _Format, GetBackstageObject()?.Format);
    set => SetProperty(ref _Format, value);
  }
  private string? _Format;
}