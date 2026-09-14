namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties of the bar function. 
///   If this element is omitted, the bar assumes its default location of top (the mathematical overbar). 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.BarProperties))]
[DataContract]
[XmlRoot("BarProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Bar))]
public partial class BarProperties: ModelElement<DXM.BarProperties>
{
  /// <summary>
  ///   Specifies vertical position of the bar.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BarProperties.Position))]
  public VerticalJustification? Position
  {
    get => GetProperty<VerticalJustification>(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private VerticalJustification? _Position;

  /// <summary>
  ///   Specifies formatting of bar function argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BarProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
