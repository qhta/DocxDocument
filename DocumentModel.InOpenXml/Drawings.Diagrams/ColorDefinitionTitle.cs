namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Title.
/// </summary>
[OpenXmlType(typeof(DXDD.ColorDefinitionTitle))]
[DataContract]
[XmlRoot("ColorDefinitionTitle", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(ColorDefinition))]
public partial class ColorDefinitionTitle: ModelElement<DXDD.ColorDefinitionTitle>
{
  /// <summary>
  ///   Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorDefinitionTitle.Language))]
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
  [OpenXmlProperty(nameof(DXDD.ColorDefinitionTitle.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}