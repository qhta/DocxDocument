namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Description.
/// </summary>
[OpenXmlType(typeof(DXDD.ColorTransformDescription))]
[DataContract]
[XmlRoot("ColorTransformDescription", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(ColorDefinition))]
public partial class ColorTransformDescription: ModelElement<DXDD.ColorTransformDescription>
{
  /// <summary>
  ///   Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformDescription.Language))]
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
  [OpenXmlProperty(nameof(DXDD.ColorTransformDescription.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}