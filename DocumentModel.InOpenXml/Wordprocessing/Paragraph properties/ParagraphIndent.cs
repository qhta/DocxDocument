namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents indentation settings for a paragraph in a WordprocessingML document.
/// </summary>
[DataContract]
[XmlRoot("ParagraphIndent", Namespace = "DocumentModel.Wordprocessing")]
[SimpleType]
public partial class ParagraphIndent: ModelElement<DXW.Indentation>
{
  /// <summary>
  /// Raw copy fields.
  /// </summary>
  /// <param name="otherInstance"></param>
  public override void CopyFrom(ModelElement otherInstance)
  {
    if (otherInstance is ParagraphIndent other)
    {
      _Distance = other._Distance;
      _Chars = other._Chars;
    }
  }

  /// <summary>
  /// Prevents serialization of the ParagraphIndent element if all properties are null, indicating that no intent settings are defined.
  /// </summary>
  /// <returns>True if all properties are null; otherwise, false.</returns>
  public override bool IsEmpty()
  {
    return Distance == null && Chars == null;
  }

  /// <summary>
  /// Intent specified in twentieths of a point.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public Twips? Distance
  {
    get => _Distance;
    set => SetProperty(ref _Distance, value);
  }
  private Twips? _Distance;

  /// <summary>
  /// Intent between lines, specified in line units.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public Int32? Chars
  {
    get => _Chars;
    set => SetProperty(ref _Chars, value);
  }
  private Int32? _Chars;

  /// <summary>
  /// Converts intent settings from the provided source values,
  /// allowing for the creation of a ParagraphIndent instance based on existing document properties.
  /// </summary>
  /// <param name = "sourceVal">The source value for the intent in twips of the paragraph.</param>
  /// <param name = "sourceChars">The source value for the line intent in characters of the paragraph.</param>
  /// <returns>A new instance of ParagraphIndent with the specified settings.</returns>
  public void FromOpenXml(DX.StringValue? sourceVal, DX.Int32Value? sourceChars)
  {
    Distance = (sourceVal?.Value) != null ? new Twips(sourceVal.Value) : null;
    Chars = sourceChars?.Value;
  }

  /// <summary>
  /// Converts the current instance to a tuple of Open XML value types representing the value and character count settings.
  /// </summary>
  /// <remarks>This method is typically used to facilitate interoperability with Open XML SDK types when
  /// serializing or manipulating document elements.</remarks>
  /// <returns>A tuple containing the value as a StringValue and the character count as an Int32Value. Each element is null if the corresponding property is not set.</returns>
  public (DX.StringValue? sourceVal, DX.Int32Value? sourceChars) ToOpenXml()
  {
    return (Distance != null ? new DX.StringValue(Distance.ToString()) : null, Chars != null ? new DX.Int32Value(Chars.Value) : null);
  }

  /// <summary>
  /// Converts the indentation settings to a string, preserving both distance and characters when specified.
  /// </summary>
  /// <returns>"{Distance}; {Chars} chars", "{Chars} chars", "{Distance}", or null if no settings are defined.</returns>
  public override string? ToString()
  {
    var distance = Distance?.ToString(MeasureUnit.Points);
    if (Chars != null)
    {
      var chars = $"{Chars.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)} chars";
      return distance != null ? $"{distance}; {chars}" : chars;
    }
    return distance;
  }

  /// <summary>
  /// Parses paragraph indentation from a distance, a character count, or both separated by a semicolon.
  /// </summary>
  /// <param name="value">A value such as "24pt", "240 chars", or "24pt; 240 chars".</param>
  /// <returns>A ParagraphIndent instance corresponding to the provided string.</returns>
  /// <exception cref="FormatException">Thrown if the string cannot be parsed into a valid ParagraphIndent instance.</exception>
  public static ParagraphIndent Parse(string value)
  {
    if (TryParse(value, out ParagraphIndent? result))
      return result!;
    throw new FormatException($"Invalid ParagraphIndent value: '{value}'");
  }

  /// <summary>
  /// Attempts to parse a string representation of paragraph intent settings and returns a corresponding ParagraphIndent instance if successful.
  /// </summary>
  /// <param name="value">The string representation of the paragraph intent settings.</param>
  /// <param name="result">When this method returns, contains the ParagraphIndent instance equivalent to the value, if the conversion succeeded, or null if the conversion failed.</param>
  /// <returns>true if the value was converted successfully; otherwise, false.</returns>
  public static bool TryParse(string value, out ParagraphIndent? result)
  {
    result = null;
    if (string.IsNullOrWhiteSpace(value))
      return false;

    value = value.Trim();
    var parts = value.Split(';');
    if (parts.Length > 2)
      return false;

    var indent = new ParagraphIndent();
    var charsPart = parts[parts.Length - 1].Trim();
    if (charsPart.EndsWith("chars", StringComparison.OrdinalIgnoreCase))
    {
      var number = charsPart.Substring(0, charsPart.Length - 5).Trim();
      if (!int.TryParse(number, System.Globalization.NumberStyles.Integer,
          System.Globalization.CultureInfo.InvariantCulture, out var chars))
        return false;
      indent.Chars = chars;
      if (parts.Length == 2)
      {
        if (!Twips.TryParse(parts[0].Trim(), out var distance))
          return false;
        indent.Distance = distance;
      }
      result = indent;
      return true;
    }

    if (parts.Length != 1 || !Twips.TryParse(value, out var twips))
      return false;
    indent.Distance = twips;
    result = indent;
    return true;
  }
}
