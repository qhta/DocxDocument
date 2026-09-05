namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Title.
/// </summary>
[OpenXmlType(typeof(DXDD.Title))]
[DataContract]
[XmlRoot("Title", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Title: ModelElement<DXDD.Title>
{
  /// <summary>
  ///   Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Title.Language))]
  public string? Language
  {
    get => GetStringProperty(ref _Language, GetBackstageElement()?.Language);
    set => UpdateStringField(ref _Language, value);
  }

  private string? _Language;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Title.Val))]
  public string? Val
  {
    get => GetStringProperty(ref _Val, GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value);
  }

  private string? _Val;
}