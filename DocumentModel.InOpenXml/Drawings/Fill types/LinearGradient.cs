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
 public Int32? Angle { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

 /// <summary>
 ///   Scaled
 /// </summary>
 [DefaultValue(false)]
 public Boolean Scaled { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}