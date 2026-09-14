namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Description.
/// </summary>
[OpenXmlType(typeof(DXDD.Description))]
[DataContract]
[XmlRoot("Description", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(LayoutDefinition))]
public partial class Description: ModelElement<DXDD.Description>
{
  /// <summary>
  ///   Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Description.Language))]
  public string? Language
  {
    get => GetProperty(ref _Language, GetBackstageObject()?.Language);
    set => SetProperty(ref _Language, value);
  }
  private string? _Language;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Description.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}