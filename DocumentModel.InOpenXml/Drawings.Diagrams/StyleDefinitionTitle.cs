namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Title.
/// </summary>
[OpenXmlType(typeof(DXDD.StyleDefinitionTitle))]
[DataContract]
[XmlRoot("StyleDefinitionTitle", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(StyleDefinition))]
public partial class StyleDefinitionTitle: ModelElement<DXDD.StyleDefinitionTitle>
{
  /// <summary>
  ///   Natural Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinitionTitle.Language))]
  public string? Language
  {
    get => GetProperty(ref _Language, GetBackstageObject()?.Language);
    set => SetProperty(ref _Language, value);
  }
  private string? _Language;

  /// <summary>
  ///   Description Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinitionTitle.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}