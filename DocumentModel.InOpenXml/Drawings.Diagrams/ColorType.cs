namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the ColorsType Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.ColorsType))]
[DataContract]
[XmlRoot("Color", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ColorType : Drawings.ColorType
{
  /// <summary>
  /// Creates ColorType with internal color;
  /// </summary>
  /// <param name="internalColor"></param>
  public ColorType(Color internalColor): base(internalColor) { }

  /// <summary>
  ///   Color Application Method Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorsType.Method))]
  public ColorApplicationMethod? Method
  {
    get => GetProperty(ref _Method);
    set => SetProperty(ref _Method, value);
  }
  private ColorApplicationMethod? _Method;

  /// <summary>
  ///   Hue Direction
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorsType.HueDirection))]
  public HueDirection? HueDirection
  {
    get => GetProperty(ref _HueDirection);
    set => SetProperty(ref _HueDirection, value);
  }
  private HueDirection? _HueDirection;
}
