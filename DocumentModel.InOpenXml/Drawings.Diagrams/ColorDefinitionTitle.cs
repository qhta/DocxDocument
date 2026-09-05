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
    get => GetStringProperty(ref _Language, GetBackstageElement()?.Language);
    set => UpdateStringField(ref _Language, value);
  }

  private string? _Language;

  /// <summary>
  ///   Description Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorDefinitionTitle.Val))]
  public string? Val
  {
    get => GetStringProperty(ref _Val, GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value);
  }

  private string? _Val;
}