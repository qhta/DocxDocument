namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Title.
/// </summary>
[OpenXmlType(typeof(DXDD.StyleDefinitionTitle))]
[DataContract]
[XmlRoot("StyleDefinitionTitle", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class StyleDefinitionTitle: ModelElement<DXDD.StyleDefinitionTitle>
{
  /// <summary>
  ///   Natural Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinitionTitle.Language))]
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
  [OpenXmlProperty(nameof(DXDD.StyleDefinitionTitle.Val))]
  public string? Val
  {
    get => GetStringProperty(ref _Val, GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value);
  }

  private string? _Val;
}