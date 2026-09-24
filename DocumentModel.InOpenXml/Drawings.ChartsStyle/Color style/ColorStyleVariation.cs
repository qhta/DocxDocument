namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Describes a variation of a color style, allowing adjustments to tint, shade, alpha, hue, saturation, luminance, and color channels for chart elements.
/// </summary>
[DataContract]
[XmlRoot("ColorStyleVariation", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class ColorStyleVariation : ModelElement
{
  /// <summary>
  /// Tint adjustment value for the color variation.
  /// </summary>
  public Int32? Tint
  {
    get => GetProperty(ref _Tint);
    set => SetProperty(ref _Tint, value);
  }
  private Int32? _Tint;
  /// <summary>
  /// Shade adjustment value for the color variation.
  /// </summary>
  public Int32? Shade
  {
    get => GetProperty(ref _Shade);
    set => SetProperty(ref _Shade, value);
  }
  private Int32? _Shade;

  /// <summary>
  /// Indicates if the complement of the color is used.
  /// </summary>
  [DefaultValue(false)]
  public Boolean Complement { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  /// <summary>
  /// Indicates if the inverse of the color is used.
  /// </summary>
  [DefaultValue(false)]
  public Boolean Inverse { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  /// <summary>
  /// Indicates if the color is converted to grayscale.
  /// </summary>
  [DefaultValue(false)]
  public Boolean Gray { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Alpha (opacity) value for the color variation.
  /// </summary>
  public Int32? Alpha
  {
    get => GetProperty(ref _Alpha);
    set => SetProperty(ref _Alpha, value);
  }
  private Int32? _Alpha;
  /// <summary>
  /// Offset applied to the alpha value.
  /// </summary>
  public Int32? AlphaOffset
  {
    get => GetProperty(ref _AlphaOffset);
    set => SetProperty(ref _AlphaOffset, value);
  }
  private Int32? _AlphaOffset;
  /// <summary>
  /// Modulation factor for the alpha value.
  /// </summary>
  public Int32? AlphaModulation
  {
    get => GetProperty(ref _AlphaModulation);
    set => SetProperty(ref _AlphaModulation, value);
  }
  private Int32? _AlphaModulation;
  /// <summary>
  /// Hue value for the color variation.
  /// </summary>
  public Int32? Hue
  {
    get => GetProperty(ref _Hue);
    set => SetProperty(ref _Hue, value);
  }
  private Int32? _Hue;
  /// <summary>
  /// Offset applied to the hue value.
  /// </summary>
  public Int32? HueOffset
  {
    get => GetProperty(ref _HueOffset);
    set => SetProperty(ref _HueOffset, value);
  }
  private Int32? _HueOffset;
  /// <summary>
  /// Modulation factor for the hue value.
  /// </summary>
  public Int32? HueModulation
  {
    get => GetProperty(ref _HueModulation);
    set => SetProperty(ref _HueModulation, value);
  }
  private Int32? _HueModulation;
  /// <summary>
  /// Saturation value for the color variation.
  /// </summary>
  public Int32? Saturation
  {
    get => GetProperty(ref _Saturation);
    set => SetProperty(ref _Saturation, value);
  }
  private Int32? _Saturation;
  /// <summary>
  /// Offset applied to the saturation value.
  /// </summary>
  public Int32? SaturationOffset
  {
    get => GetProperty(ref _SaturationOffset);
    set => SetProperty(ref _SaturationOffset, value);
  }
  private Int32? _SaturationOffset;
  /// <summary>
  /// Modulation factor for the saturation value.
  /// </summary>
  public Int32? SaturationModulation
  {
    get => GetProperty(ref _SaturationModulation);
    set => SetProperty(ref _SaturationModulation, value);
  }
  private Int32? _SaturationModulation;
  /// <summary>
  /// Luminance value for the color variation.
  /// </summary>
  public Int32? Luminance
  {
    get => GetProperty(ref _Luminance);
    set => SetProperty(ref _Luminance, value);
  }
  private Int32? _Luminance;
  /// <summary>
  /// Offset applied to the luminance value.
  /// </summary>
  public Int32? LuminanceOffset
  {
    get => GetProperty(ref _LuminanceOffset);
    set => SetProperty(ref _LuminanceOffset, value);
  }
  private Int32? _LuminanceOffset;
  /// <summary>
  /// Modulation factor for the luminance value.
  /// </summary>
  public Int32? LuminanceModulation
  {
    get => GetProperty(ref _LuminanceModulation);
    set => SetProperty(ref _LuminanceModulation, value);
  }
  private Int32? _LuminanceModulation;
  /// <summary>
  /// Red channel value for the color variation.
  /// </summary>
  public Int32? Red
  {
    get => GetProperty(ref _Red);
    set => SetProperty(ref _Red, value);
  }
  private Int32? _Red;
  /// <summary>
  /// Offset applied to the red channel value.
  /// </summary>
  public Int32? RedOffset
  {
    get => GetProperty(ref _RedOffset);
    set => SetProperty(ref _RedOffset, value);
  }
  private Int32? _RedOffset;
  /// <summary>
  /// Modulation factor for the red channel value.
  /// </summary>
  public Int32? RedModulation
  {
    get => GetProperty(ref _RedModulation);
    set => SetProperty(ref _RedModulation, value);
  }
  private Int32? _RedModulation;
  /// <summary>
  /// Green channel value for the color variation.
  /// </summary>
  public Int32? Green
  {
    get => GetProperty(ref _Green);
    set => SetProperty(ref _Green, value);
  }
  private Int32? _Green;
  /// <summary>
  /// Offset applied to the green channel value.
  /// </summary>
  public Int32? GreenOffset
  {
    get => GetProperty(ref _GreenOffset);
    set => SetProperty(ref _GreenOffset, value);
  }
  private Int32? _GreenOffset;
  /// <summary>
  /// Modulation factor for the green channel value.
  /// </summary>
  public Int32? GreenModulation
  {
    get => GetProperty(ref _GreenModulation);
    set => SetProperty(ref _GreenModulation, value);
  }
  private Int32? _GreenModulation;
  /// <summary>
  /// Blue channel value for the color variation.
  /// </summary>
  public Int32? Blue
  {
    get => GetProperty(ref _Blue);
    set => SetProperty(ref _Blue, value);
  }
  private Int32? _Blue;
  /// <summary>
  /// Offset applied to the blue channel value.
  /// </summary>
  public Int32? BlueOffset
  {
    get => GetProperty(ref _BlueOffset);
    set => SetProperty(ref _BlueOffset, value);
  }
  private Int32? _BlueOffset;
  /// <summary>
  /// Modulation factor for the blue channel value.
  /// </summary>
  public Int32? BlueModulation
  {
    get => GetProperty(ref _BlueModulation);
    set => SetProperty(ref _BlueModulation, value);
  }
  private Int32? _BlueModulation;

  /// <summary>
  /// Indicates if gamma correction is applied to the color.
  /// </summary>
  [DefaultValue(false)]
  public Boolean Gamma { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  /// <summary>
  /// Indicates if inverse gamma correction is applied to the color.
  /// </summary>
  [DefaultValue(false)]
  public Boolean InverseGamma { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}