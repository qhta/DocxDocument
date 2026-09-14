namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   GroupStyle Label Description.
/// </summary>
[OpenXmlType(typeof(DXDD.StyleLabelDescription))]
[DataContract]
[XmlRoot("StyleLabelDescription", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(StyleDefinition))]
public partial class StyleLabelDescription: ModelElement<DXDD.StyleLabelDescription>
{
  /// <summary>
  ///   Natural Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabelDescription.Language))]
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
  [OpenXmlProperty(nameof(DXDD.StyleLabelDescription.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}