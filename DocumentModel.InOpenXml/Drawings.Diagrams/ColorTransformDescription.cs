namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Description.
/// </summary>
[OpenXmlType(typeof(DXDD.ColorTransformDescription))]
[DataContract]
[XmlRoot("ColorTransformDescription", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ColorTransformDescription: ModelElement<DXDD.ColorTransformDescription>
{
  /// <summary>
  ///   Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformDescription.Language))]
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
  [OpenXmlProperty(nameof(DXDD.ColorTransformDescription.Val))]
  public string? Val
  {
    get => GetStringProperty(ref _Val, GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value);
  }

  private string? _Val;
}