namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the name of a glossary document entry or building block in a WordprocessingML document.
/// This class provides properties for the entry name value and a flag indicating whether the entry is built-in, enabling advanced management and identification of reusable document parts.
/// </summary>
[OpenXmlType(typeof(DXW.DocPartName))]
[DataContract]
[XmlRoot("DocPartName", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocPartProperties))]
public partial class DocPartName: ModelElement<DXW.DocPartName>
{
  /// <summary>
  /// Name value of the entry, specifying the unique identifier or display name for the glossary document entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartName.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;

  /// <summary>
  /// Indicates whether the entry is a built-in (decorated) entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartName.Decorated))]
  public bool? Decorated
  {
    get => GetProperty<bool>(ref _Decorated, GetBackstageObject()?.Decorated);
    set => SetProperty(ref _Decorated, value);
  }
  private bool? _Decorated;
}