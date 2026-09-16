namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Represents a style color configuration for chart elements, supporting value, tint, shade, alpha, hue, saturation, luminance, color channels, and various color effects.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Alpha</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulation</description></item>
/// <item><description>DocumentModel.Drawings.AlphaOffset</description></item>
/// <item><description>DocumentModel.Drawings.Blue</description></item>
/// <item><description>DocumentModel.Drawings.BlueModulation</description></item>
/// <item><description>DocumentModel.Drawings.BlueOffset</description></item>
/// <item><description>DocumentModel.Drawings.Complement</description></item>
/// <item><description>DocumentModel.Drawings.Gamma</description></item>
/// <item><description>DocumentModel.Drawings.Gray</description></item>
/// <item><description>DocumentModel.Drawings.Green</description></item>
/// <item><description>DocumentModel.Drawings.GreenModulation</description></item>
/// <item><description>DocumentModel.Drawings.GreenOffset</description></item>
/// <item><description>DocumentModel.Drawings.Hue</description></item>
/// <item><description>DocumentModel.Drawings.HueModulation</description></item>
/// <item><description>DocumentModel.Drawings.HueOffset</description></item>
/// <item><description>DocumentModel.Drawings.Inverse</description></item>
/// <item><description>DocumentModel.Drawings.InverseGamma</description></item>
/// <item><description>DocumentModel.Drawings.Luminance</description></item>
/// <item><description>DocumentModel.Drawings.LuminanceModulation</description></item>
/// <item><description>DocumentModel.Drawings.LuminanceOffset</description></item>
/// <item><description>DocumentModel.Drawings.Red</description></item>
/// <item><description>DocumentModel.Drawings.RedModulation</description></item>
/// <item><description>DocumentModel.Drawings.RedOffset</description></item>
/// <item><description>DocumentModel.Drawings.Saturation</description></item>
/// <item><description>DocumentModel.Drawings.SaturationModulation</description></item>
/// <item><description>DocumentModel.Drawings.SaturationOffset</description></item>
/// <item><description>DocumentModel.Drawings.Shade</description></item>
/// <item><description>DocumentModel.Drawings.Tint</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DCS.StyleColor))]
[DataContract]
[XmlRoot("StyleColor", Namespace = "DocumentModel.Drawings.ChartsStyle")]
[ChildOf(typeof(EffectReference))]
[ChildOf(typeof(FillReference))]
[ChildOf(typeof(FontReference))]
[ChildOf(typeof(LineReference))]
public partial class StyleColor : ModelElement<DXO13DCS.StyleColor>
{
  /// <summary>
  /// String value representing the color code or name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleColor.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;

  /// <summary>
  /// Tint adjustment value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Tint))]
  public Int32? Tint
  {
    get => GetElement(ref _Tint, GetBackstageObject(), typeof(DXD.Tint));
    set => SetProperty(ref _Tint, value);
  }
  private Int32? _Tint;

  /// <summary>
  /// Shade adjustment value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shade))]
  public Int32? Shade
  {
    get => GetElement(ref _Shade, GetBackstageObject(), typeof(DXD.Shade));
    set => SetProperty(ref _Shade, value);
  }
  private Int32? _Shade;

  /// <summary>
  /// Indicates if the complement of the color is used.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Complement))]
  public Boolean? Complement
  {
    get => GetElement(ref _Complement, GetBackstageObject(), typeof(DXD.Complement));
    set => SetProperty(ref _Complement, value);
  }
  private Boolean? _Complement;

  /// <summary>
  /// Indicates if the inverse of the color is used.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Inverse))]
  public Boolean? Inverse
  {
    get => GetElement(ref _Inverse, GetBackstageObject(), typeof(DXD.Inverse));
    set => SetProperty(ref _Inverse, value);
  }
  private Boolean? _Inverse;

  /// <summary>
  /// Indicates if the color is converted to grayscale.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Gray))]
  public Boolean? Gray
  {
    get => GetElement(ref _Gray, GetBackstageObject(), typeof(DXD.Gray));
    set => SetProperty(ref _Gray, value);
  }
  private Boolean? _Gray;

  /// <summary>
  /// Alpha (opacity) value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Alpha))]
  public Int32? Alpha
  {
    get => GetElement(ref _Alpha, GetBackstageObject(), typeof(DXD.Alpha));
    set => SetProperty(ref _Alpha, value);
  }
  private Int32? _Alpha;

  /// <summary>
  /// Offset applied to the alpha value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaOffset))]
  public Int32? AlphaOffset
  {
    get => GetElement(ref _AlphaOffset, GetBackstageObject(), typeof(DXD.AlphaOffset));
    set => SetProperty(ref _AlphaOffset, value);
  }
  private Int32? _AlphaOffset;

  /// <summary>
  /// Modulation factor for the alpha value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulation))]
  public Int32? AlphaModulation
  {
    get => GetElement(ref _AlphaModulation, GetBackstageObject(), typeof(DXD.AlphaModulation));
    set => SetProperty(ref _AlphaModulation, value);
  }
  private Int32? _AlphaModulation;

  /// <summary>
  /// Hue value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Hue))]
  public Int32? Hue
  {
    get => GetElement(ref _Hue, GetBackstageObject(), typeof(DXD.Hue));
    set => SetProperty(ref _Hue, value);
  }
  private Int32? _Hue;

  /// <summary>
  /// Offset applied to the hue value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HueOffset))]
  public Int32? HueOffset
  {
    get => GetElement(ref _HueOffset, GetBackstageObject(), typeof(DXD.HueOffset));
    set => SetProperty(ref _HueOffset, value);
  }
  private Int32? _HueOffset;

  /// <summary>
  /// Modulation factor for the hue value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HueModulation))]
  public Int32? HueModulation
  {
    get => GetElement(ref _HueModulation, GetBackstageObject(), typeof(DXD.HueModulation));
    set => SetProperty(ref _HueModulation, value);
  }
  private Int32? _HueModulation;

  /// <summary>
  /// Saturation value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Saturation))]
  public Int32? Saturation
  {
    get => GetElement(ref _Saturation, GetBackstageObject(), typeof(DXD.Saturation));
    set => SetProperty(ref _Saturation, value);
  }
  private Int32? _Saturation;

  /// <summary>
  /// Offset applied to the saturation value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.SaturationOffset))]
  public Int32? SaturationOffset
  {
    get => GetElement(ref _SaturationOffset, GetBackstageObject(), typeof(DXD.SaturationOffset));
    set => SetProperty(ref _SaturationOffset, value);
  }
  private Int32? _SaturationOffset;

  /// <summary>
  /// Modulation factor for the saturation value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.SaturationModulation))]
  public Int32? SaturationModulation
  {
    get => GetElement(ref _SaturationModulation, GetBackstageObject(), typeof(DXD.SaturationModulation));
    set => SetProperty(ref _SaturationModulation, value);
  }
  private Int32? _SaturationModulation;

  /// <summary>
  /// Luminance value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Luminance))]
  public Int32? Luminance
  {
    get => GetElement(ref _Luminance, GetBackstageObject(), typeof(DXD.Luminance));
    set => SetProperty(ref _Luminance, value);
  }
  private Int32? _Luminance;

  /// <summary>
  /// Offset applied to the luminance value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LuminanceOffset))]
  public Int32? LuminanceOffset
  {
    get => GetElement(ref _LuminanceOffset, GetBackstageObject(), typeof(DXD.LuminanceOffset));
    set => SetProperty(ref _LuminanceOffset, value);
  }
  private Int32? _LuminanceOffset;

  /// <summary>
  /// Modulation factor for the luminance value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LuminanceModulation))]
  public Int32? LuminanceModulation
  {
    get => GetElement(ref _LuminanceModulation, GetBackstageObject(), typeof(DXD.LuminanceModulation));
    set => SetProperty(ref _LuminanceModulation, value);
  }
  private Int32? _LuminanceModulation;

  /// <summary>
  /// Red channel value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Red))]
  public Int32? Red
  {
    get => GetElement(ref _Red, GetBackstageObject(), typeof(DXD.Red));
    set => SetProperty(ref _Red, value);
  }
  private Int32? _Red;

  /// <summary>
  /// Offset applied to the red channel value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.RedOffset))]
  public Int32? RedOffset
  {
    get => GetElement(ref _RedOffset, GetBackstageObject(), typeof(DXD.RedOffset));
    set => SetProperty(ref _RedOffset, value);
  }
  private Int32? _RedOffset;

  /// <summary>
  /// Modulation factor for the red channel value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.RedModulation))]
  public Int32? RedModulation
  {
    get => GetElement(ref _RedModulation, GetBackstageObject(), typeof(DXD.RedModulation));
    set => SetProperty(ref _RedModulation, value);
  }
  private Int32? _RedModulation;

  /// <summary>
  /// Green channel value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Green))]
  public Int32? Green
  {
    get => GetElement(ref _Green, GetBackstageObject(), typeof(DXD.Green));
    set => SetProperty(ref _Green, value);
  }
  private Int32? _Green;

  /// <summary>
  /// Offset applied to the green channel value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GreenOffset))]
  public Int32? GreenOffset
  {
    get => GetElement(ref _GreenOffset, GetBackstageObject(), typeof(DXD.GreenOffset));
    set => SetProperty(ref _GreenOffset, value);
  }
  private Int32? _GreenOffset;

  /// <summary>
  /// Modulation factor for the green channel value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GreenModulation))]
  public Int32? GreenModulation
  {
    get => GetElement(ref _GreenModulation, GetBackstageObject(), typeof(DXD.GreenModulation));
    set => SetProperty(ref _GreenModulation, value);
  }
  private Int32? _GreenModulation;

  /// <summary>
  /// Blue channel value for the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Blue))]
  public Int32? Blue
  {
    get => GetElement(ref _Blue, GetBackstageObject(), typeof(DXD.Blue));
    set => SetProperty(ref _Blue, value);
  }
  private Int32? _Blue;

  /// <summary>
  /// Offset applied to the blue channel value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlueOffset))]
  public Int32? BlueOffset
  {
    get => GetElement(ref _BlueOffset, GetBackstageObject(), typeof(DXD.BlueOffset));
    set => SetProperty(ref _BlueOffset, value);
  }
  private Int32? _BlueOffset;

  /// <summary>
  /// Modulation factor for the blue channel value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlueModulation))]
  public Int32? BlueModulation
  {
    get => GetElement(ref _BlueModulation, GetBackstageObject(), typeof(DXD.BlueModulation));
    set => SetProperty(ref _BlueModulation, value);
  }
  private Int32? _BlueModulation;

  /// <summary>
  /// Indicates if gamma correction is applied to the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Gamma))]
  public Boolean? Gamma
  {
    get => GetElement(ref _Gamma, GetBackstageObject(), typeof(DXD.Gamma));
    set => SetProperty(ref _Gamma, value);
  }
  private Boolean? _Gamma;

  /// <summary>
  /// Indicates if inverse gamma correction is applied to the color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.InverseGamma))]
  public Boolean? InverseGamma
  {
    get => GetElement(ref _InverseGamma, GetBackstageObject(), typeof(DXD.InverseGamma));
    set => SetProperty(ref _InverseGamma, value);
  }
  private Boolean? _InverseGamma;
}
