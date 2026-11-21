namespace DocumentModel.Drawings;

[ChildOf(typeof(AlphaInverse))]

[ChildOf(typeof(BackgroundColor))]

[ChildOf(typeof(BulletColor))]

[ChildOf(typeof(DMD.ChartDrawings.OpenXmlSolidColorFillPropertiesElement))]

[ChildOf(typeof(DMD.ChartsStyle.EffectReference))]

[ChildOf(typeof(DMD.ChartsStyle.FillReference))]

[ChildOf(typeof(DMD.ChartsStyle.FontReference))]

[ChildOf(typeof(DMD.ChartsStyle.LineReference))]

[ChildOf(typeof(ColorReplacement))]

[ChildOf(typeof(ColorType))]

[ChildOf(typeof(ContourColor))]

[ChildOf(typeof(CustomColor))]

[ChildOf(typeof(DMD.Diagrams.ColorType))]

[ChildOf(typeof(DMD.Diagrams.EffectColorList))]

[ChildOf(typeof(DMD.Diagrams.FillColor))]

[ChildOf(typeof(DMD.Diagrams.LineColorList))]

[ChildOf(typeof(DMD.Diagrams.TextEffectColorList))]

[ChildOf(typeof(DMD.Diagrams.TextFillColorList))]

[ChildOf(typeof(DMD.Diagrams.TextLineColorList))]

[ChildOf(typeof(Duotone))]

[ChildOf(typeof(EffectReference))]

[ChildOf(typeof(ExtrusionColor))]

[ChildOf(typeof(FillReference))]

[ChildOf(typeof(FontReference))]

[ChildOf(typeof(ForegroundColor))]

[ChildOf(typeof(Glow))]

[ChildOf(typeof(GradientStop))]

[ChildOf(typeof(Highlight))]

[ChildOf(typeof(InnerShadow))]

[ChildOf(typeof(LineReference))]

[ChildOf(typeof(OuterShadow))]

[ChildOf(typeof(PresetShadow))]

[ChildOf(typeof(SolidFill))]

[ChildOf(typeof(StyleMatrixReferenceType))]

public partial class SchemeColor : IColor
{
  /// <summary>
  /// Value of the color as RGB uint.
  /// </summary>
  [NotMapped]
  [XmlIgnore]
  [JsonIgnore]
  public override UInt32 ARGB
  {
    get
    {
      DMD.ColorType? colorScheme = null;
      if (this.Index is not null)
        colorScheme = ParentDocument?.Theme?.ThemeElements?.ColorScheme?.GetColor(this.Index.Value);
      return (colorScheme as IColor)?.ARGB ??
             (uint)((uint?)LastColor ^ 0xFF000000 ?? (uint)PresetColors.Auto ^ 0xFF000000);
    }
    set => LastColor = value ^ 0xFF000000;
  }

  /// <summary>
  /// Name of the color. It may be used to specify a color by name, such as "Accent1", "Accent2", etc.
  /// If the color is not found in the SchemeColors enumeration, the exception is raised.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public override string? Name
  {
    get
    {
      var schemeColorField = typeof(SchemeColors).GetFields(BindingFlags.Public | BindingFlags.Static).FirstOrDefault(f => f.GetValue(null)?.Equals(this.ARGB ^ 0xFF000000) == true);
      return schemeColorField?.Name;
    }

    set
    {
      if (value is null)
        return;
      if (Enum.TryParse<SchemeColors>(value, out var schemeColor))
      {
        this.Index = schemeColor;
        return;
      }

      throw new ArgumentException($"The provided color name '{value}' is not recognized as a valid scheme color.");
    }
  }

}
