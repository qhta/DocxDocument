namespace DocumentModel.Drawings;

/// <summary>
/// Represents the outcome of a classification process, including the outcome type and any additional extension data.
/// </summary>
[OpenXmlType(typeof(DXO21DDC.ClassificationOutcome))]
[DataContract]
[XmlRoot("ClassificationOutcome", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtension))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtension<>))]
public partial class ClassificationOutcome: ModelElement<DXO21DDC.ClassificationOutcome>
{
  /// <summary>
  /// Classification outcome type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DDC.ClassificationOutcome.ClassificationOutcomeType))]
  public ClassificationOutcomeType? ClassificationOutcomeType
  {
    get => GetProperty<ClassificationOutcomeType>(ref _ClassificationOutcomeType, GetBackstageObject()?.ClassificationOutcomeType);
    set => SetProperty(ref _ClassificationOutcomeType, value);
  }
  private ClassificationOutcomeType? _ClassificationOutcomeType;

}