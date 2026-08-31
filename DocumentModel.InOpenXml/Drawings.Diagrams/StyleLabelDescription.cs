namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   GroupStyle Label Description.
/// </summary>
[OpenXmlType(typeof(DXDD.StyleLabelDescription))]
[DataContract]
[XmlRoot("StyleLabelDescription", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class StyleLabelDescription: ModelElement<DXDD.StyleLabelDescription>
{
  /// <summary>
  ///   Natural Languages
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabelDescription.Language))]
  public string? Language
  {
    get => _Language ??= GetObjectProperty<string>(GetBackstageElement()?.Language);
    set => UpdateField(ref _Language, value, nameof(Language));
  }

  private string? _Language;

  /// <summary>
  ///   Description Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabelDescription.Val))]
  public string? Val
  {
    get => _Val ??= GetObjectProperty<string>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value, nameof(Val));
  }

  private string? _Val;
}