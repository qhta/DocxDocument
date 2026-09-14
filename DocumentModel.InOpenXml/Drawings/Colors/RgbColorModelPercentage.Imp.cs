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

[ChildOf(typeof(SchemeColorDef))]

[ChildOf(typeof(SolidFill))]

[ChildOf(typeof(StyleMatrixReferenceType))]

public partial class RgbColorModelPercentage : IColor
{
  /// <summary>
  /// Value of the color as RGB uint.
  /// </summary>
  [NotMapped]
  [XmlIgnore]
  [JsonIgnore]
  public override UInt32 ARGB
  {
    get => (((UInt32)(AlphaFactor * 255) << 24) | (((UInt32)(RedFactor * 255)) << 16) | (((UInt32)(GreenFactor * 255) << 8)) | ((UInt32)(BlueFactor * 255)));
    set
    {
      RedFactor = ((value >> 16) & 0xFF) / 255.0;
      GreenFactor = ((value >> 8) & 0xFF) / 255.0;
      BlueFactor = (value & 0xFF) / 255.0;
      AlphaFactor = ((value >> 24) & 0xFF) / 255.0;
    }
  }

}
