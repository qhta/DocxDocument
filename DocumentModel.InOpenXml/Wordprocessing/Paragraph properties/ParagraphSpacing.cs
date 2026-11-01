namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents line spacing settings for a paragraph in a WordprocessingML document.
/// This class provides properties for specifying spacing in twentieths of a point, line units, and automatic spacing, enabling advanced control over paragraph layout and readability.
/// </summary>
[DataContract]
[XmlRoot("ParagraphSpacing", Namespace = "DocumentModel.Wordprocessing")]
[SimpleType]
public partial class ParagraphSpacing : ModelElement<DXW.SpacingBetweenLines>
{
  /// <summary>
  /// Prevents serialization of the ParagraphSpacing element if all properties are null, indicating that no spacing settings are defined.
  /// </summary>
  /// <returns>True if all properties are null; otherwise, false.</returns>
  public override bool IsEmpty()
  {
    return Distance == null && Lines == null && AutoSpacing == null;
  }

  /// <summary>
  /// Raw copy fields.
  /// </summary>
  /// <param name="otherInstance"></param>
  public override void CopyFrom(ModelElement otherInstance)
  {
    if (otherInstance is ParagraphSpacing other)
    {
      _Distance = other._Distance;
      _Lines = other._Lines;
      _AutoSpacing = other._AutoSpacing;
    }
  }


  /// <summary>
  /// Spacing specified in twentieths of a point.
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
  /// Spacing between lines, specified in line units.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public Int32? Lines
  {
    get => _Lines;
    set => SetProperty(ref _Lines, value);
  }
  private Int32? _Lines;

  /// <summary>
  /// Indicates whether spacing is determined automatically.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public bool? AutoSpacing
  {
    get => _AutoSpacing;
    set => SetProperty(ref _AutoSpacing, value);
  }
  private bool? _AutoSpacing;

  /// <summary>
  /// Converts spacing settings from the provided source values,
  /// allowing for the creation of a SpacingBeforeOrAfter instance based on existing document properties.
  /// </summary>
  /// <param name = "sourceVal">The source value for the spacing before the paragraph.</param>
  /// <param name = "sourceLines">The source value for the line spacing before the paragraph.</param>
  /// <param name = "sourceAutoSpacing">The source value for the automatic spacing before the paragraph.</param>
  /// <returns>A new instance of SpacingBeforeOrAfter with the specified settings.</returns>
  public void FromOpenXml(DX.StringValue? sourceVal, DX.Int32Value? sourceLines, DX.OnOffValue? sourceAutoSpacing)
  {
    Distance = (sourceVal?.Value) != null ? new Twips(sourceVal.Value) : null;
    Lines = sourceLines?.Value;
    AutoSpacing = sourceAutoSpacing?.Value;
  }

  /// <summary>
  /// Converts the current instance to a tuple of Open XML value types representing the value, line count, and auto
  /// spacing settings.
  /// </summary>
  /// <remarks>This method is typically used to facilitate interoperability with Open XML SDK types when
  /// serializing or manipulating document elements.</remarks>
  /// <returns>A tuple containing the value as a StringValue, the line count as an Int32Value, and the auto spacing setting as an
  /// OnOffValue. Each element is null if the corresponding property is not set.</returns>
  public (DX.StringValue? sourceVal, DX.Int32Value? sourceLines, DX.OnOffValue? sourceAutoSpacing) ToOpenXml()
  {
    return (Distance != null ? new DX.StringValue(Distance.ToString()) : null, Lines != null ? new DX.Int32Value(Lines.Value) : null, AutoSpacing != null ? new DX.OnOffValue(AutoSpacing.Value) : null);
  }

  /// <summary>
  /// Converts the current spacing settings to a human-readable string representation, indicating whether spacing is automatic, specified in lines, or specified in twentieths of a point.
  /// </summary>
  /// <returns>"auto", "{Chars} lines", "{Distance}", or null if no settings are defined.</returns>
  public override string? ToString()
  {
    List<string> ss = new List<string>();
    if (AutoSpacing == true)
      ss.Add("auto");
    if (Lines != null)
      ss.Add($"{Lines} lines");
    else
    if (Distance != null)
      ss.Add($"{Distance.ToString(MeasureUnit.Points)}");

    return String.Join(" ", ss);
  }

  /// <summary>
  /// Parses a string representation of paragraph spacing settings and returns a corresponding ParagraphSpacing instance.
  /// </summary>
  /// <param name="value">The string representation of the paragraph spacing settings.</param>
  /// <returns>A ParagraphSpacing instance corresponding to the provided string.</returns>
  /// <exception cref="FormatException">Thrown if the string cannot be parsed into a valid ParagraphSpacing instance.</exception>
  public static ParagraphSpacing Parse(string value)
  {
    if (TryParse(value, out ParagraphSpacing? result))
      return result!;
    throw new FormatException($"Invalid ParagraphSpacing value: '{value}'");
  }

  /// <summary>
  /// Attempts to parse a string representation of paragraph spacing settings and returns a corresponding ParagraphSpacing instance if successful.
  /// </summary>
  /// <param name="str">The string representation of the paragraph spacing settings.</param>
  /// <param name="result">When this method returns, contains the ParagraphSpacing instance equivalent to the value, if the conversion succeeded, or null if the conversion failed.</param>
  /// <returns>true if the value was converted successfully; otherwise, false.</returns>
  public static bool TryParse(string str, out ParagraphSpacing? result)
  {
    result = null;
    if (string.IsNullOrWhiteSpace(str))
      return false;
    var spacing = new ParagraphSpacing();
    if (str.StartsWith("auto", StringComparison.OrdinalIgnoreCase))
    {
      spacing.AutoSpacing = true;
      result = spacing;
      str = str.Substring(4).Trim();
    }
    if (str.EndsWith("lines", StringComparison.OrdinalIgnoreCase))
    {
      var linesPart = str.Substring(0, str.Length - 5).Trim();
      if (int.TryParse(linesPart, out int lines))
      {
        spacing.Lines = lines;
        result = spacing;
      }
    }
    else
    if (Twips.TryParse(str, out Twips? twips))
    {
      spacing.Distance = twips;
      result = spacing;
    }
    return result!=null;
  }
}