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
    get => _Language ??= GetStringProperty(GetBackstageElement()?.Language);
    set => UpdateStringField(ref _Language, value, nameof(Language));
  }

  private string? _Language;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Title.Val))]
  public string? Val
  {
    get => _Val ??= GetStringProperty(GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value, nameof(Val));
  }

  private string? _Val;
}