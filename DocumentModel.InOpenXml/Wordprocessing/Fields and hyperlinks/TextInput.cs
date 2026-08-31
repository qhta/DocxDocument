namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties of a text box form field in a WordprocessingML document.
/// This class provides properties for the form field type, default value, maximum length, and formatting, enabling advanced configuration and management of interactive text input fields within forms and documents.
/// </summary>
[OpenXmlType(typeof(DXW.TextInput))]
[DataContract]
[XmlRoot("TextInput", Namespace = "DocumentModel.Wordprocessing")]
public partial class TextInput: ModelElement<DXW.TextInput>
{
  /// <summary>
  /// Type of the text box form field, specifying the kind of input allowed (e.g., regular text, number, date).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TextInput.TextBoxFormFieldType))]
  public TextBoxFormField? TextBoxFormFieldType
  {
    get => _TextBoxFormFieldType ??= (TextBoxFormField?)GetProperty<TextBoxFormField?>(GetBackstageElement()?.TextBoxFormFieldType);
    set => UpdateField(ref _TextBoxFormFieldType, value, nameof(TextBoxFormFieldType));
  }

  private TextBoxFormField? _TextBoxFormFieldType;

  /// <summary>
  /// Default string value for the text box form field, displayed when the form is loaded.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TextInput.DefaultTextBoxFormFieldString))]
  public string? DefaultTextBoxFormFieldString
  {
    get => _DefaultTextBoxFormFieldString ??=
      (string?)GetProperty<string?>(GetBackstageElement()?.DefaultTextBoxFormFieldString);
    set => UpdateField(ref _DefaultTextBoxFormFieldString, value, nameof(DefaultTextBoxFormFieldString));
  }

  private string? _DefaultTextBoxFormFieldString;

  /// <summary>
  /// Maximum length of input allowed in the text box form field.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TextInput.MaxLength))]
  public Int16? MaxLength
  {
    get => _MaxLength ??= (Int16?)GetProperty<Int16?>(GetBackstageElement()?.MaxLength);
    set => UpdateField(ref _MaxLength, value, nameof(MaxLength));
  }

  private Int16? _MaxLength;

  /// <summary>
  /// Formatting string for the text box form field, specifying input or display formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TextInput.Format))]
  public string? Format
  {
    get => _Format ??= (string?)GetProperty<string?>(GetBackstageElement()?.Format);
    set => UpdateField(ref _Format, value, nameof(Format));
  }

  private string? _Format;
}