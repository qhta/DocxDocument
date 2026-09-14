namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Choose Element.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.DiagramChooseElse</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.DiagramChooseIf</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.Choose))]
[DataContract]
[XmlRoot("Choose", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramChooseElse))]
[ChildOf(typeof(DiagramChooseIf))]
[ChildOf(typeof(ForEach))]
[ChildOf(typeof(LayoutNode))]
public partial class Choose: ModelElement<DXDD.Choose>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Choose.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Diagram Choose If.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.DiagramChooseIf))]
  public DiagramChooseIf? DiagramChooseIf
  {
    get => GetElement<DiagramChooseIf, DXDD.DiagramChooseIf>(ref _DiagramChooseIf, GetBackstageObject());
    set => SetProperty(ref _DiagramChooseIf, value);
  }
  private DiagramChooseIf? _DiagramChooseIf;

  /// <summary>
  /// Diagram Choose Else.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.DiagramChooseElse))]
  public DiagramChooseElse? DiagramChooseElse
  {
    get => GetElement<DiagramChooseElse, DXDD.DiagramChooseElse>(ref _DiagramChooseElse, GetBackstageObject());
    set => SetProperty(ref _DiagramChooseElse, value);
  }
  private DiagramChooseElse? _DiagramChooseElse;
}
