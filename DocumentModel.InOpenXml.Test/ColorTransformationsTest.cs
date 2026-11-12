using DocumentModel.Drawings;

namespace DocumentModel.InOpenXml.Test;

using Math = System.Math;

/// <summary>
/// Comprehensive tests for all DocumentModel types implementing IColor.
/// </summary>
public class ColorTransformationsTest : BaseThemeTest
{
  /// <summary>
  /// Runs all IColor implementation tests.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    if (!TestTransformationTypeDiscovery(verbose)) return false;
    if (!TestColorModelConversion(verbose)) return false;
    if (!TestColorTransformations(verbose)) return false;

    return true;
  }

  /// <summary>
  /// Verifies that all known IColor implementations are discovered.
  /// </summary>
  /// <returns>True if discovery is correct; otherwise, false.</returns>
  private bool TestTransformationTypeDiscovery(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName}  ---");
    var discovered = GetIColorTransformationTypes();
    var expected = colorTransformationFactories.Select(f => f().GetType()).OrderBy(t => t.FullName).ToArray();

    if (!discovered.SequenceEqual(expected))

    {
      Console.WriteLine($"✗ {TestName} {testMethodName} FAILED");
      Console.WriteLine("Discovered:");
      foreach (var item in discovered) Console.WriteLine($"  {item}");
      Console.WriteLine("Expected:");
      foreach (var item in expected) Console.WriteLine($"  {item}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }


  private readonly List<Type> typesToConvert =
  [
    typeof(DocumentModel.Wordprocessing.WordColor),
    typeof(DocumentModel.Wordprocessing.RgbColorHex),
    typeof(DocumentModel.Wordprocessing.SchemeColor),
    typeof(DocumentModel.Drawings.RgbColorModelHex),
    typeof(DocumentModel.Drawings.RgbColorModelPercentage),
    typeof(DocumentModel.Drawings.HslColor),

  ];

  private readonly List<Func<ColorTransformation>> colorTransformationFactories =
  [
    () => new DocumentModel.Drawings.Alpha { Value = "50%"},
    () => new DocumentModel.Drawings.AlphaModulation { Value = "60%"},
    () => new DocumentModel.Drawings.AlphaOffset { Value = "20%"},
    () => new DocumentModel.Drawings.Blue { Value = "50%"},
    () => new DocumentModel.Drawings.BlueModulation { Value = "60%"},
    () => new DocumentModel.Drawings.BlueOffset { Value = "20%"},
    () => new DocumentModel.Drawings.Complement(),
    () => new DocumentModel.Drawings.Gamma(),
    () => new DocumentModel.Drawings.Gray(),
    () => new DocumentModel.Drawings.Green { Value = "50%"},
    () => new DocumentModel.Drawings.GreenModulation { Value = "60%"},
    () => new DocumentModel.Drawings.GreenOffset { Value = "20%"},
    () => new DocumentModel.Drawings.Hue { Value = "180°"},
    () => new DocumentModel.Drawings.HueModulation { Value = "60%"},
    () => new DocumentModel.Drawings.HueOffset { Value = "30°"},
    () => new DocumentModel.Drawings.Inverse(),
    () => new DocumentModel.Drawings.InverseGamma(),
    () => new DocumentModel.Drawings.Luminance { Value = "50%"},
    () => new DocumentModel.Drawings.LuminanceModulation { Value = "60%"},
    () => new DocumentModel.Drawings.LuminanceOffset { Value = "20%"},
    () => new DocumentModel.Drawings.Red { Value = "50%"},
    () => new DocumentModel.Drawings.RedModulation { Value = "60%"},
    () => new DocumentModel.Drawings.RedOffset { Value = "20%"},
    () => new DocumentModel.Drawings.Saturation { Value = "50%"},
    () => new DocumentModel.Drawings.SaturationModulation { Value = "60%"},
    () => new DocumentModel.Drawings.SaturationOffset { Value = "20%"},
    () => new DocumentModel.Drawings.Shade { Value = "40%"},
    () => new DocumentModel.Drawings.Tint { Value = "40%"}
  ];
  /// <summary>
  /// Tests conversion between all IColor implementations by serializing and deserializing each type to XML and comparing the results.
  /// </summary>
  /// <returns>True if all conversions pass; otherwise, false.</returns>
  private bool TestColorModelConversion(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName}  ---");
    var document = CreateDocumentWithInitializedThemePart();
    var theme = document.Theme!;
    var xmlString = SerializeToXml(theme);
    if (verbose)
      Console.WriteLine($"\nSerialized XML (theme):\n{xmlString}");
    var deserializedTheme = DeserializeObjectFromXml(typeof(Theme), xmlString);
    if (deserializedTheme == null)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} XML deserialization returned null for '{theme.GetType().Name}'");
      return false;
    }
    if (!TestHelper.CompareTestData(typeof(Theme), theme, deserializedTheme, "testTheme", "deserialized", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} XML Serialization/Deserialization test FAILED: {message}");
      return false;
    }

    foreach (var baseType in typesToConvert)
    {
      IColor baseColor = CreateSampleColor(baseType);

      xmlString = SerializeToXml(baseColor);
      if (verbose)
        Console.WriteLine($"\nBase color model ({baseType.Name}):\n{xmlString}");

      foreach (var otherType in typesToConvert)
      {
        IColor otherColor = (IColor)Activator.CreateInstance(otherType)!;
        otherColor.ARGB = baseColor.ARGB;
        if (otherColor is INamedColor namedOther && baseColor is INamedColor namedBase)
        {
          namedOther.Name = namedBase.Name;
        }
        if (otherColor is ITintableColor tintableOther && baseColor is ITintableColor tintableBase)
        {
          tintableOther.Tint = tintableBase.Tint;
          tintableOther.Shade = tintableBase.Shade;
        }
        xmlString = SerializeToXml(otherColor);
        if (verbose)
          Console.WriteLine($"\n  Color model conversion ({baseType.Name} -> {otherType.Name}):\n{xmlString}");

        if (!TestHelper.CompareTestData(typeof(IColor), baseColor, otherColor, "testColor", "otherColor", out message))
        {
          Console.WriteLine($"✗ {TestName} {testMethodName} FAILED: {message}");
          return false;
        }
        if (otherColor is INamedColor && baseColor is INamedColor)
          if (!TestHelper.CompareTestData(typeof(INamedColor), baseColor, otherColor, "testColor", "otherColor", out message))
          {
            Console.WriteLine($"✗ {TestName} {testMethodName} FAILED: {message}");
            return false;
          }

        if (otherColor is ITransformableColor && baseColor is ITransformableColor)
          if (!TestHelper.CompareTestData(typeof(ITransformableColor), baseColor, otherColor, "testColor", "otherColor", out message))
          {
            Console.WriteLine($"✗ {TestName} {testMethodName} FAILED: {message}");
            return false;
          }
      }

    }

    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;

  }

  /// <summary>
  /// Tests the GetEffectiveColor method for all ITransformableColor implementations by creating sample colors, applying transformations, and verifying the effective color matches expectations.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  private bool TestColorTransformations(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName}  ---");
    var document = CreateDocumentWithInitializedThemePart();
    var theme = document.Theme!;
#pragma warning disable IDE0018 // Inline variable declaration
    foreach (var type in typesToConvert)
    {
      var baseColor = CreateSampleColor(type);
      AttachToDocumentContext(baseColor, document);
      var xmlString = SerializeToXml(baseColor);
      if (verbose)
        Console.WriteLine($"\nBaseColor ({type.Name}):\n{xmlString}");
      var previousRGBA = baseColor.RGBAComponents;
      var previousHSLA = baseColor.HSLAComponents;
      if (verbose)
      {
        Console.WriteLine($"   Base R: {previousRGBA.R}, G: {previousRGBA.G}, B: {previousRGBA.B}, A: {previousRGBA.A}");
        Console.WriteLine($"   Base H: {previousHSLA.H}, S: {previousHSLA.S}, L: {previousHSLA.L}, A: {previousHSLA.A}");
      }


      if (baseColor is ITransformableColor transformableColor)
      {
        var transformations = colorTransformationFactories.Select(f => f()).ToList();
        foreach (var transformation in transformations)
        {
          transformableColor.AddTransformation(transformation);
        }
        var effectiveColor = baseColor;
        foreach (var transformation in transformableColor.GetTransformations())
        {
          if (verbose)
            Console.WriteLine($"Applying transformation: {transformation.GetType().Name}");

          var checkColor = CreateCheckColor(transformation, effectiveColor);
          effectiveColor = transformation.Transform(effectiveColor);

          var effectiveRGBA = effectiveColor.RGBAComponents;
          var effectiveHSLA = effectiveColor.HSLAComponents;
          if (verbose)
          {
            Console.WriteLine(
              $"   Effective R: {effectiveRGBA.R}, G: {effectiveRGBA.G}, B: {effectiveRGBA.B}, A: {effectiveRGBA.A}");
            Console.WriteLine(
              $"   Effective H: {effectiveHSLA.H}, S: {effectiveHSLA.S}, L: {effectiveHSLA.L}, A: {effectiveHSLA.A}");
          }

          var checkRGBA = checkColor.RGBAComponents;
          var checkHSLA = checkColor.HSLAComponents;
          string? message;
          if (!TestHelper.CompareTestData(checkHSLA, effectiveHSLA, "checkHSLA", "effectiveHSLA",
                out message))
          {
            Console.WriteLine($"✗ Color {transformation.GetType().Name} transformation test FAILED: {message}");
            return false;
          }
          if (!TestHelper.CompareTestData(checkRGBA, effectiveRGBA, "checkRGBA", "effectiveRGBA",
                out message))
          {
            Console.WriteLine($"✗ Color {transformation.GetType().Name} transformation test FAILED: {message}");
            return false;
          }
          //previousRGBA = effectiveColor.RGBAComponents;
          //previousHSLA = effectiveColor.HSLAComponents;
        }
      }

    }

    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }

  private IColor CreateCheckColor(IColorTransformation transformation,
    IColor baseColor)
  {
    if (transformation is Shade shade)
    {
      var l = baseColor.HSLAComponents.L * (shade.Value?.AsDouble() ?? 1.0);
      return new EffectiveColor(new Degrees(baseColor.HSLAComponents.H * 360), baseColor.HSLAComponents.S, l, baseColor.HSLAComponents.A);
    }
    if (transformation is Tint tint)
    {
      var l = baseColor.HSLAComponents.L * (tint.Value?.AsDouble() ?? 1.0) + (1 - (tint.Value?.AsDouble() ?? 1.0));
      return new EffectiveColor(new Degrees(baseColor.HSLAComponents.H * 360), baseColor.HSLAComponents.S, l, baseColor.HSLAComponents.A);
    }

    if (transformation is Hue hue)
    {
      var HSLA = baseColor.HSLAComponents;
      var h = hue.Value?.AsDouble() ?? HSLA.H;
      return new EffectiveColor(new Degrees(h * 360), HSLA.S, HSLA.L, HSLA.A);
    }
    if (transformation is HueOffset hueOffset)
    {
      var HSLA = baseColor.HSLAComponents;
      var h = HSLA.H;
      h += hueOffset.Value?.AsDouble() ?? 0.0;
      return new EffectiveColor(new Degrees(h * 360), HSLA.S, HSLA.L, HSLA.A);
    }
    if (transformation is HueModulation hueModulation)
    {
      var HSLA = baseColor.HSLAComponents;
      var h = HSLA.H;
      h *= hueModulation.Value?.AsDouble() ?? 1.0;
      return new EffectiveColor(new Degrees(h * 360), HSLA.S, HSLA.L, HSLA.A);
    }

    if (transformation is Alpha alpha)
    {
      var RGBA = baseColor.RGBAComponents;
      var a = alpha.Value?.AsDouble() ?? RGBA.A;
      return new EffectiveColor() { Red = RGBA.R, Green = RGBA.G, Blue = RGBA.B, Alpha = a };
    }
    if (transformation is AlphaOffset alphaOffset)
    {
      var RGBA = baseColor.RGBAComponents;
      var a = RGBA.A + (alphaOffset.Value?.AsDouble() ?? 0.0);
      return new EffectiveColor() { Red = RGBA.R, Green = RGBA.G, Blue = RGBA.B, Alpha = a };
    }
    if (transformation is AlphaModulation alphaModulation)
    {
      var RGBA = baseColor.RGBAComponents;
      var a = RGBA.A * (alphaModulation.Value?.AsDouble() ?? 1.0);
      return new EffectiveColor() { Red = RGBA.R, Green = RGBA.G, Blue = RGBA.B, Alpha = a };
    }

    if (transformation is Blue blue)
    {
      var RGBA = baseColor.RGBAComponents;
      var b = blue.Value?.AsDouble() ?? RGBA.B;
      return new EffectiveColor() { Red = RGBA.R, Green = RGBA.G, Blue = b, Alpha = RGBA.A };
    }
    if (transformation is BlueOffset blueOffset)
    {
      var RGBA = baseColor.RGBAComponents;
      var b = RGBA.B + (blueOffset.Value?.AsDouble() ?? 0.0);
      return new EffectiveColor() { Red = RGBA.R, Green = RGBA.G, Blue = b, Alpha = RGBA.A };
    }
    if (transformation is BlueModulation blueModulation)
    {
      var RGBA = baseColor.RGBAComponents;
      var b = RGBA.B * (blueModulation.Value?.AsDouble() ?? 1.0);
      return new EffectiveColor() { Red = RGBA.R, Green = RGBA.G, Blue = b, Alpha = RGBA.A };
    }

    if (transformation is Green green)
    {
      var RGBA = baseColor.RGBAComponents;
      var g = green.Value?.AsDouble() ?? RGBA.G;
      return new EffectiveColor() { Red = RGBA.R, Green = g, Blue = RGBA.B, Alpha = RGBA.A };
    }
    if (transformation is GreenOffset greenOffset)
    {
      var RGBA = baseColor.RGBAComponents;
      var g = RGBA.G + (greenOffset.Value?.AsDouble() ?? 0.0);
      return new EffectiveColor() { Red = RGBA.R, Green = g, Blue = RGBA.B, Alpha = RGBA.A };
    }
    if (transformation is GreenModulation greenModulation)
    {
      var RGBA = baseColor.RGBAComponents;
      var g = RGBA.G * (greenModulation.Value?.AsDouble() ?? 1.0);
      return new EffectiveColor() { Red = RGBA.R, Green = g, Blue = RGBA.B, Alpha = RGBA.A };
    }

    if (transformation is Red red)
    {
      var RGBA = baseColor.RGBAComponents;
      var r = red.Value?.AsDouble() ?? RGBA.R;
      return new EffectiveColor() { Red = r, Green = RGBA.G, Blue = RGBA.B, Alpha = RGBA.A };
    }
    if (transformation is RedOffset redOffset)
    {
      var RGBA = baseColor.RGBAComponents;
      var r = RGBA.R + (redOffset.Value?.AsDouble() ?? 0.0);
      return new EffectiveColor() { Red = r, Green = RGBA.G, Blue = RGBA.B, Alpha = RGBA.A };
    }
    if (transformation is RedModulation redModulation)
    {
      var RGBA = baseColor.RGBAComponents;
      var r = RGBA.R * (redModulation.Value?.AsDouble() ?? 1.0);
      return new EffectiveColor() { Red = r, Green = RGBA.G, Blue = RGBA.B, Alpha = RGBA.A };
    }

    if (transformation is Saturation saturation)
    {
      var HSLA = baseColor.HSLAComponents;
      var s = saturation.Value?.AsDouble() ?? HSLA.S;
      return new EffectiveColor(new Degrees(HSLA.H * 360), s, HSLA.L, HSLA.A);
    }
    if (transformation is SaturationOffset saturationOffset)
    {
      var HSLA = baseColor.HSLAComponents;
      var s = HSLA.S + (saturationOffset.Value?.AsDouble() ?? 0.0);
      return new EffectiveColor(new Degrees(HSLA.H * 360), s, HSLA.L, HSLA.A);
    }
    if (transformation is SaturationModulation saturationModulation)
    {
      var HSLA = baseColor.HSLAComponents;
      var s = HSLA.S * (saturationModulation.Value?.AsDouble() ?? 1.0);
      return new EffectiveColor(new Degrees(HSLA.H * 360), s, HSLA.L, HSLA.A);
    }

    if (transformation is Luminance luminance)
    {
      var HSLA = baseColor.HSLAComponents;
      var l = luminance.Value?.AsDouble() ?? HSLA.L;
      return new EffectiveColor(new Degrees(HSLA.H * 360), HSLA.S, l, HSLA.A);
    }
    if (transformation is LuminanceOffset luminanceOffset)
    {
      var HSLA = baseColor.HSLAComponents;
      var l = HSLA.L + (luminanceOffset.Value?.AsDouble() ?? 0.0);
      return new EffectiveColor(new Degrees(HSLA.H * 360), HSLA.S, l, HSLA.A);
    }
    if (transformation is LuminanceModulation luminanceModulation)
    {
      var HSLA = baseColor.HSLAComponents;
      var l = HSLA.L * (luminanceModulation.Value?.AsDouble() ?? 1.0);
      return new EffectiveColor(new Degrees(HSLA.H * 360), HSLA.S, l, HSLA.A);
    }

    if (transformation is Complement)
    {
      var HSLA = baseColor.HSLAComponents;
      var h = (HSLA.H + 0.5) % 1.0; // Shift hue by 180 degrees to get the complement
      return new EffectiveColor(new Degrees(h * 360), HSLA.S, HSLA.L, HSLA.A);
    }

    if (transformation is Inverse)
    {
      var rgba = baseColor.RGBAComponents;
      var r = 1.0 - rgba.R; // Invert red component
      var g = 1.0 - rgba.G; // Invert green component
      var b = 1.0 - rgba.B; // Invert blue component
      var a = rgba.A;
      return new EffectiveColor { RGBAComponents = (r, g, b, a) };
    }

    if (transformation is Gray)
    {
      var rgba = baseColor.RGBAComponents;
      var grayValue = rgba.R * 0.3 + rgba.G * 0.59 + rgba.B * 0.11;
      return new EffectiveColor { RGBAComponents = (grayValue, grayValue, grayValue, rgba.A) };
    }

    if (transformation is Gamma)
    {
      var rgba = baseColor.RGBAComponents;
      var gammaValue = 2.2;
      var r = Math.Pow(rgba.R, 1.0 / gammaValue);
      var g = Math.Pow(rgba.G, 1.0 / gammaValue);
      var b = Math.Pow(rgba.B, 1.0 / gammaValue);
      var a = rgba.A;
      return new EffectiveColor { RGBAComponents = (r, g, b, a) };
    }


    if (transformation is InverseGamma)
    {
      var rgba = baseColor.RGBAComponents;
      var gammaValue = 2.2;
      var r = Math.Pow(rgba.R, gammaValue);
      var g = Math.Pow(rgba.G, gammaValue);
      var b = Math.Pow(rgba.B, gammaValue);
      var a = rgba.A;
      return new EffectiveColor { RGBAComponents = (r, g, b, a) };
    }
    return baseColor;
  }

  /// <summary>
  /// Returns all non-abstract classes in the model assembly that implement an interface named IColor.
  /// </summary>
  /// <returns>Collection of discovered IColor implementation types.</returns>
  private List<Type> GetIColorTransformationTypes()
  {
    var assembly = typeof(DocumentModel.Drawings.ColorType).Assembly;
    var colorTypes = assembly.GetTypes()
      .Where(t => !t.IsAbstract && t.GetInterfaces().Any(i => i.Name == "IColorTransformation"))
      .OrderBy(item => item.FullName).ToList();

    return colorTypes;
  }

  /// <summary>
  /// Creates representative sample data for each IColor implementation type.
  /// </summary>
  /// <param name="colorType">The concrete color implementation type.</param>
  /// <returns>A populated color instance.</returns>
  private IColor CreateSampleColor(Type colorType)
  {
    if (colorType == typeof(Drawings.HslColor))
      return new DocumentModel.Drawings.HslColor
      {
        Hue = new Degrees(210),
        Saturation = new Percentage("50%"),
        Luminance = new Percentage("40%"),
        Tint = new Percentage("20%"),
        //Shade = new Percentage("40%"),
      };

    if (colorType == typeof(Drawings.PresetColor))
      return new DocumentModel.Drawings.PresetColor
      {
        Index = PresetColors.Red,
        Tint = new Percentage("20%"),
        //Shade = new Percentage("40%"),
      };
    if (colorType == typeof(Drawings.RgbColorModelHex))
      return new DocumentModel.Drawings.RgbColorModelHex()
      {
        Value = (HexColor)0x336699,
        //Tint = new Percentage("20%"),
        Shade = new Percentage("40%"),
      };
    if (colorType == typeof(Drawings.RgbColorModelPercentage))
      return new DocumentModel.Drawings.RgbColorModelPercentage
      {
        Red = new Percentage("20%"),
        Green = new Percentage("40%"),
        Blue = new Percentage("60%"),
        Tint = new Percentage("20%"),
        //Shade = new Percentage("40%"),
      };
    if (colorType == typeof(Drawings.SchemeColor))
      return new DocumentModel.Drawings.SchemeColor
      {
        Index = SchemeColors.Accent3,
        Tint = new Percentage("20%"),
        Shade = new Percentage("40%"),
      };
    if (colorType == typeof(Drawings.SystemColor))
      return new DocumentModel.Drawings.SystemColor
      {
        Index = SystemColors.WindowText,
        //LastColor = (HexColor)0x112233,
        Tint = new Percentage("20%"),
        //Shade = new Percentage("40%"),
      };
    if (colorType == typeof(DocumentModel.Wordprocessing.WordColor))
      return new DocumentModel.Wordprocessing.WordColor
      {
        Value = (HexColor)0x336699,
        //ThemeColor = DMD.SchemeColors.Text1,
        Tint = new HexPercent("20%"),
        //Shade = new HexPercent("20%"),
      };
    if (colorType == typeof(DocumentModel.Wordprocessing.RgbColorHex))
      return new DocumentModel.Wordprocessing.RgbColorHex
      {
        Value = (HexColor)0x336699,
        Tint = new HexPercent("20%"),
        //Shade = new HexPercent("40%"),
      };
    if (colorType == typeof(DocumentModel.Wordprocessing.SchemeColor))
      return new DocumentModel.Wordprocessing.SchemeColor
      {
        Index = DMD.SchemeColors.Dark2,
        LastColor = (HexColor)0x336699,
        Tint = new Percentage("20%"),
        // Shade = new Percentage("40%"),
      };
    throw new NotSupportedException($"Unsupported IColor type '{colorType.FullName}'.");
  }

}
