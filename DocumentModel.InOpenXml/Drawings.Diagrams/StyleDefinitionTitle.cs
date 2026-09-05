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
    get => _Language ??= GetStringProperty(GetBackstageElement()?.Language);
    set => UpdateStringField(ref _Language, value, nameof(Language));
  }

  private string? _Language;

  /// <summary>
  ///   Description Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinitionTitle.Val))]
  public string? Val
  {
    get => _Val ??= GetStringProperty(GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value, nameof(Val));
  }

  private string? _Val;
}