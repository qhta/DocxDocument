namespace DocumentModel.Drawings;

/// <summary>
/// Represents build diagram options, including build type, reverse animation, and additional extension settings for diagram elements.
/// </summary>
[OpenXmlType(typeof(DXD.BuildDiagram))]
[DataContract]
[XmlRoot("BuildDiagram", Namespace = "DocumentModel.Drawings")]
public partial class BuildDiagram: ModelElement<DXD.BuildDiagram> // , ExtendableElement
{
  /// <summary>
  /// Build type or sequence for the diagram.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BuildDiagram.Build))]
  public string? Build
  {
    get => GetStringProperty(ref _Build, GetBackstageElement()?.Build);
    set => UpdateStringField(ref _Build, value);
  }

  private string? _Build;

  /// <summary>
  /// Indicates whether the animation should be reversed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BuildDiagram.ReverseAnimation))]
  public bool? ReverseAnimation
  {
    get => GetValueProperty<bool>(ref _ReverseAnimation, GetBackstageElement()?.ReverseAnimation);
    set => UpdateField(ref _ReverseAnimation, value);
  }

  private bool? _ReverseAnimation;
}