namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents status text associated with a form field in a WordprocessingML document.
/// This class provides properties for the type and value of status text, enabling advanced user feedback and contextual information for interactive form fields within documents.
/// </summary>
[OpenXmlType(typeof(DXW.StatusText))]
[DataContract]
[XmlRoot("StatusText", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(FormFieldData))]
public partial class StatusText: ModelElement<DXW.StatusText>
{
  /// <summary>
  /// Type of status text, specifying the context or display mode (e.g., tooltip, status bar).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StatusText.Type))]
  public InfoTextType? Type
  {
    get => GetProperty<InfoTextType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private InfoTextType? _Type;

  /// <summary>
  /// Value of the status text, containing the actual information or message to be displayed to the user.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.StatusText.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}