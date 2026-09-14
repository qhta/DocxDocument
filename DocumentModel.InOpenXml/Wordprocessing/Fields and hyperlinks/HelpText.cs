namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents help text associated with a form field in a WordprocessingML document.
/// This class provides properties for the type and value of help text, enabling advanced user guidance and contextual assistance for interactive form fields within documents.
/// </summary>
[OpenXmlType(typeof(DXW.HelpText))]
[DataContract]
[XmlRoot("HelpText", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(FormFieldData))]
public partial class HelpText: ModelElement<DXW.HelpText>
{
  /// <summary>
  /// Type of help text, specifying the context or display mode (e.g., tooltip, status bar).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.HelpText.Type))]
  public InfoTextType? Type
  {
    get => GetProperty<InfoTextType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private InfoTextType? _Type;

  /// <summary>
  /// Value of the help text, containing the actual guidance or information to be displayed to the user.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.HelpText.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}