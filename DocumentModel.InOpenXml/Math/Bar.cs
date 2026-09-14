namespace DocumentModel.Math;

/// <summary>
///   This element specifies the bar function, consisting of a base argument and an overbar or underbar, as in ÂŻa and _đť‘Ž.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.BarProperties</description></item>
/// <item><description>DocumentModel.Math.Base</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Bar))]
[DataContract]
[XmlRoot("Bar", Namespace = "DocumentModel.Math")]
public partial class Bar: ModelElement<DXM.Bar>, ICommonMathContent
{
  /// <summary>
  ///   Specifies formatting properties of bar function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Bar.BarProperties))]
  public BarProperties? BarProperties
  {
    get => GetProperty<BarProperties>(ref _BarProperties, GetBackstageObject()?.BarProperties);
    set => SetProperty(ref _BarProperties, value);
  }
  private BarProperties? _BarProperties;

  /// <summary>
  ///   Specifies the argument of bar function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Bar.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
