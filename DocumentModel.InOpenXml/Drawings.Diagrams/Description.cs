namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Description.
/// </summary>
[OpenXmlType(typeof(DXDD.Description))]
[DataContract]
[XmlRoot("Description", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Description: ModelElement<DXDD.Description>
{
  /// <summary>
  ///   Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Description.Language))]
  public string? Language
  {
    get => _Language ??= (string?)GetProperty<string?>(GetBackstageElement()?.Language);
    set => UpdateField(ref _Language, value, nameof(Language));
  }

  private string? _Language;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Description.Val))]
  public string? Val
  {
    get => _Val ??= (string?)GetProperty<string?>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value, nameof(Val));
  }

  private string? _Val;
}