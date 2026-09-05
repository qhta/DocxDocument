namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Choose Element.
/// </summary>
[OpenXmlType(typeof(DXDD.Choose))]
[DataContract]
[XmlRoot("Choose", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Choose: ModelElement<DXDD.Choose>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Choose.Name))]
  public string? Name
  {
    get => _Name ??= GetStringProperty(GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  /// Diagram Choose If.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.DiagramChooseIf))]
  public DiagramChooseIf? DiagramChooseIf
  {
    get => GetElement<DiagramChooseIf, DXDD.DiagramChooseIf>(ref _DiagramChooseIf, GetBackstageElement());
    set => UpdateField(ref _DiagramChooseIf, value, nameof(DiagramChooseIf));
  }

  private DiagramChooseIf? _DiagramChooseIf;

  /// <summary>
  /// Diagram Choose Else.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.DiagramChooseElse))]
  public DiagramChooseElse? DiagramChooseElse
  {
    get => GetElement<DiagramChooseElse, DXDD.DiagramChooseElse>(ref _DiagramChooseElse, GetBackstageElement());
    set => UpdateField(ref _DiagramChooseElse, value, nameof(DiagramChooseElse));
  }

  private DiagramChooseElse? _DiagramChooseElse;
}