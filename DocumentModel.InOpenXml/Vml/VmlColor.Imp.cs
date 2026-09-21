namespace DocumentModel.Vml;

public partial class VmlColor : IColor, INamedColor
{
  /// <summary>
  /// Value of the color as RGB uint.
  /// </summary>
  [NotMapped]
  [XmlIgnore]
  [JsonIgnore]
  public UInt32 ARGB
  {
    get
    {
      if (Value is not null)
      {
        if (TryParseHex(this.Value, out var parsedValue))
          return parsedValue ^ 0xFF000000;
        if (Enum.TryParse<PresetColors>(this.Value, out var presetColor))
        {
          return new HexColor((uint)presetColor ^ 0xFF000000);
        }

      }
      return (uint)PresetColors.Auto ^ 0xFF000000;
    }
  
    set => this.Value = (value ^ 0xFF000000).ToString("X6");
  }

  private bool TryParseHex(string str, out UInt32 value)
  {
    var k = str.IndexOf(" [");
    if (k >= 0)
      str = str.Substring(0, k);
    if (UInt32.TryParse(str, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var byteValue))
    {
      value = byteValue;
      return true;
    }
    value = 0;
    return false; 
  }

  /// <summary>
  /// Red component of the color as percentage value.
  /// The value is between 0 and 1, where 0 represents no red and 1 represents full red (255 in RGB).
  /// This is derived from the RGB+ value, where the red component is extracted and converted to a percentage.
  /// Setting this property will update the RGB+ value accordingly, modifying only the red component while preserving the green and blue components.
  /// </summary>
  [NotMapped]
  [XmlIgnore]
  [JsonIgnore]
  public double? Red
  {
    get => ((this.ARGB >> 16) & 0xFF) / 255.0;
    set
    {
      if (value is null)
        return;
      var red = (UInt32)System.Math.Round((double)value * 255.0);
      this.ARGB = (UInt32)(this.ARGB) & 0x00FFFF | (red << 16);
    }
  }

  /// <summary>
  /// Green component of the color as percentage value.
  /// The value is between 0 and 1, where 0 represents no green and 1 represents full green (255 in RGB).
  /// This is derived from the RGB+ value, where the green component is extracted and converted to a percentage.
  /// Setting this property will update the RGB+ value accordingly, modifying only the green component while preserving the red and blue components.
  /// </summary>
  [NotMapped]
  [XmlIgnore]
  [JsonIgnore]
  public double? Green
  {
    get => ((this.ARGB >> 8) & 0xFF) / 255.0;
    set
    {
      if (value is null)
        return;
      var green = (UInt32)System.Math.Round((double)value * 255.0);
      this.ARGB = (UInt32)(this.ARGB) & 0xFF00FF | (green << 8);
    }
  }

  /// <summary>
  /// Blue component of the color as percentage value.
  /// The value is between 0 and 1, where 0 represents no blue and 1 represents full blue (255 in RGB).
  /// This is derived from the RGB+ value, where the blue component is extracted and converted to a percentage.
  /// Setting this property will update the RGB+ value accordingly, modifying only the blue component while preserving the red and green components.
  /// </summary>
  [NotMapped]
  [XmlIgnore]
  [JsonIgnore]
  public double? Blue
  {
    get => (this.ARGB & 0xFF) / 255.0;
    set
    {
      if (value is null)
        return;
      var blue = (UInt32)System.Math.Round((double)value * 255.0);
      this.ARGB = (UInt32)(this.ARGB) & 0xFFFF00 | blue;
    }
  }

  /// <summary>
  /// Alpha component of the color as percentage value.
  /// The value is between 0 and 1, where 0 represents fully transparent and 1 represents fully opaque (255 in RGB).
  /// This is derived from the RGB+ value, where the alpha component is extracted and converted to a percentage.
  /// Setting this property will update the RGB+ value accordingly, modifying only the alpha component while preserving the red, green, and blue components.
  /// </summary>
  [NotMapped]
  [XmlIgnore]
  [JsonIgnore]
  public double? Alpha
  {
    get => ((this.ARGB >> 24) & 0xFF) / 255.0;
    set
    {
      if (value is null)
        return;
      var alpha = (UInt32)System.Math.Round((double)value * 255.0);
      this.ARGB = (UInt32)(this.ARGB) & 0x00FFFFFF | (alpha << 24);
    }
  }

  /// <summary>
  /// Gets or sets the RGB components of the color as a tuple of double values between 0 and 1.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public (double R, double G, double B, double A) RGBAComponents
  {
    get => (this.Red ?? 0, this.Green ?? 0, this.Blue ?? 0, this.Alpha ?? 0);
    set
    {
      this.Red = value.R;
      this.Green = value.G;
      this.Blue = value.B;
      this.Alpha = value.A;
    }
  }

  /// <summary>
  /// Gets or sets the HSL components of the color as a tuple of double values between 0 and 1.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public (double H, double S, double L, double A) HSLAComponents
  {
    get
    {
      var (R, G, B, A) = this.RGBAComponents;
      var (H, S, L) = DMD.Hsl2Rgb.ToHSL(R, G, B);
      return (H, S, L, A);
    }
    set
    {
      var (R, G, B) = DMD.Hsl2Rgb.FromHSL(value.H, value.S, value.L);
      this.RGBAComponents = (R, G, B, value.A);
    }
  }

  /// <summary>
  /// Name of the color. It may be used to specify a color by name.
  /// If the color is not found in the PresetColors enumeration, the exception is raised.
  /// </summary>
  string? INamedColor.Name
  {
    get
    {
      var presetColorField = typeof(PresetColors).GetFields(BindingFlags.Public | BindingFlags.Static).FirstOrDefault(f => f.GetValue(null)?.Equals(this.ARGB ^ 0xFF000000) == true);
      return presetColorField?.Name;
    }

    set
    {
      if (value is null)
        return;
      if (Enum.TryParse<PresetColors>(value, out var presetColor))
      {
        this.ARGB = (UInt32)presetColor ^ 0xFF000000;
        return;
      }

      throw new ArgumentException($"The provided color name '{value}' is not recognized as a valid preset color.");
    }
  }
}
