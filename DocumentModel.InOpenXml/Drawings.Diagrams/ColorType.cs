namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the ColorsType Class.
/// </summary>
[OpenXmlType(typeof(DXDD.ColorsType))]
[DataContract]
[XmlRoot("Color", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ColorType : Drawings.ColorType
{
  /// <summary>
  ///   Color Application Method Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorsType.Method))]
  public ColorApplicationMethod? Method
  {
    get => GetProperty(ref _Method, GetBackstageElement(), "Method");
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
    get => GetProperty(ref _HueDirection, GetBackstageElement(), "HueDirection");
    set => SetProperty(ref _HueDirection, value);
  }
  private HueDirection? _HueDirection;
}
