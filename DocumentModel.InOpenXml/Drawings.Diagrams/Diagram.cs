namespace DocumentModel.Drawings;

/// <summary>
///   Diagram to Animate.
/// </summary>
[OpenXmlType(typeof(DXD.Diagram))]
[DataContract]
[XmlRoot("Diagram", Namespace = "DocumentModel.Drawings")]
public partial class Diagram: ModelElement<DXD.Diagram>
{
  /// <summary>
  ///   Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Diagram.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Animation Build Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Diagram.BuildStep))]
  public DiagramBuildStep? BuildStep
  {
    get => GetValueProperty<DiagramBuildStep>(ref _BuildStep, GetBackstageElement()?.BuildStep);
    set => UpdateField(ref _BuildStep, value);
  }

  private DiagramBuildStep? _BuildStep;
}