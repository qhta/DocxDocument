namespace DocumentModel.Drawings;
/// <summary>
///   Linear Gradient Fill.
/// </summary>
[DataContract]
[XmlRoot("LinearGradientFill", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.GradientFill))]
public partial class LinearGradient : ModelElement<DXD.LinearGradientFill>
{
  /// <summary>
  ///   Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LinearGradientFill.Angle))]
  public Degrees? Angle
  {
    get => GetProperty(ref _Angle);
    set => SetProperty(ref _Angle, value);
  }
  private Degrees? _Angle;

 /// <summary>
 ///   Scaled
 /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LinearGradientFill.Scaled))]
  public Boolean? Scaled
  {
    get => GetProperty(ref _Scaled);
    set => SetProperty(ref _Scaled, value);
  }
  private Boolean? _Scaled;
}