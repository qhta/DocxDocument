namespace DocumentModel.Math;

/// <summary>
///   This element specifies the border-box object, consisting of a border drawn around an instance of mathematical text 
///   (such as a formula or equation). If borderBoxPr is omitted then the default behavior of borderBox is a rectangular border 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.BorderBoxProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.BorderBox))]
[DataContract]
[XmlRoot("BorderBox", Namespace = "DocumentModel.Math")]
public partial class BorderBox: ModelElement<DXM.BorderBox>, ICommonMathContent
{
  /// <summary>
  ///   Specifies properties of border-box object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBox.BorderBoxProperties))]
  public BorderBoxProperties? BorderBoxProperties
  {
    get => GetProperty<BorderBoxProperties>(ref _BorderBoxProperties, GetBackstageObject()?.BorderBoxProperties);
    set => SetProperty(ref _BorderBoxProperties, value);
  }
  private BorderBoxProperties? _BorderBoxProperties;

  /// <summary>
  ///   Specifies the argument of border-box function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBox.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
