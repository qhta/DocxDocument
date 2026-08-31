namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents help text associated with a form field in a WordprocessingML document.
/// This class provides properties for the type and value of help text, enabling advanced user guidance and contextual assistance for interactive form fields within documents.
/// </summary>
[OpenXmlType(typeof(DXW.HelpText))]
[DataContract]
[XmlRoot("HelpText", Namespace = "DocumentModel.Wordprocessing")]
public partial class HelpText: ModelElement<DXW.HelpText>
{
  /// <summary>
  /// Type of help text, specifying the context or display mode (e.g., tooltip, status bar).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.HelpText.Type))]
  public InfoTextType? Type
  {
    get => _Type ??= (InfoTextType?)GetProperty<InfoTextType?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private InfoTextType? _Type;

  /// <summary>
  /// Value of the help text, containing the actual guidance or information to be displayed to the user.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.HelpText.Val))]
  public string? Val
  {
    get => _Val ??= (string?)GetProperty<string?>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value, nameof(Val));
  }

  private string? _Val;
}