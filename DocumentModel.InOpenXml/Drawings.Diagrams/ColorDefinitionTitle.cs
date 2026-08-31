namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Title.
/// </summary>
[OpenXmlType(typeof(DXDD.ColorDefinitionTitle))]
[DataContract]
[XmlRoot("ColorDefinitionTitle", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ColorDefinitionTitle: ModelElement<DXDD.ColorDefinitionTitle>
{
  /// <summary>
  ///   Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorDefinitionTitle.Language))]
  public string? Language
  {
    get => _Language ??= (string?)GetProperty<string?>(GetBackstageElement()?.Language);
    set => UpdateField(ref _Language, value, nameof(Language));
  }

  private string? _Language;

  /// <summary>
  ///   Description Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorDefinitionTitle.Val))]
  public string? Val
  {
    get => _Val ??= (string?)GetProperty<string?>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value, nameof(Val));
  }

  private string? _Val;
}