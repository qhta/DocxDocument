namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents the properties for a linear gradient shade applied to a drawing element in a Wordprocessing document.
/// This class provides configuration for the angle and scaling of the linear gradient, enabling precise control over gradient direction and behavior.
/// </summary>
[OpenXmlType(typeof(DXO10W.LinearShadeProperties))]
[DataContract]
[XmlRoot("LinearShadeProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMD.GradientFillProperties))]
[ChildOf(typeof(GradientFillProperties))]
public partial class LinearShadeProperties : ModelElement<DXO10W.LinearShadeProperties>
{
  /// <summary>
  /// The angle of the linear gradient, specified in degrees, determining the direction of the gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.LinearShadeProperties.Angle))]
  public Int32? Angle
  {
    get => GetProperty(ref _Angle, GetBackstageObject()?.Angle);
    set => SetProperty(ref _Angle, value);
  }
  private Int32? _Angle;

  /// <summary>
  /// Indicates whether the gradient is scaled to fit the shape, affecting how the gradient is rendered within the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.LinearShadeProperties.Scaled))]
  public Boolean? Scaled
  {
    get => GetProperty(ref _Scaled, GetBackstageObject()?.Scaled);
    set => SetProperty(ref _Scaled, value);
  }
  private Boolean? _Scaled;
}