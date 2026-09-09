namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the spacing settings between lines in a paragraph for a WordprocessingML document.
/// This class provides properties for specifying the spacing value and the rule used to determine line spacing, enabling advanced control over paragraph layout and readability.
/// </summary>
[DataContract]
[XmlRoot("Interline", Namespace = "DocumentModel.Wordprocessing")]
[SimpleType]
public partial class Interline : ModelElement
{
  /// <summary>
  /// Spacing between lines in the paragraph, specified in twentieths of a point or as a multiple of line height.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public Twips? Distance
  {
    get => _distance;
    set => SetProperty(ref _distance, value);
  }
  private Twips? _distance;

  /// <summary>
  /// Type of spacing rule applied between lines (e.g., auto, exact, at least, multiple).
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public LineSpacingRule? Rule
  {
    get => _rule;
    set => SetProperty(ref _rule, value);
  }
  private LineSpacingRule? _rule;

  /// <summary>
  /// Returns a string representation of the Interline object, reflecting the line spacing rule and distance in a human-readable format.
  /// </summary>
  /// <returns>"auto" if the rule is auto, exact {distance}, at least {distance}, or just {distance} if no rule is specified.</returns>
  public override string? ToString()
  {
    if (Rule == LineSpacingRule.Auto)
      return "auto";
    var distanceStr = Distance!=null ? Distance.ToString(MeasureUnit.Points) : string.Empty;
    if (Rule == LineSpacingRule.Exact)
      return $"exact {distanceStr}";
    if (Rule == LineSpacingRule.AtLeast)
      return $"at least {distanceStr}";
    if (Distance != null)
      return $"{distanceStr}";
    return null;
  }

  /// <summary>
  /// Parses a string representation of line spacing into an Interline object.
  /// </summary>
  /// <param name="value">The string representation of line spacing to parse.</param>
  /// <returns>The parsed Interline object.</returns>
  /// <exception cref="FormatException">Thrown if the string cannot be parsed into an Interline object.</exception>
  public static Interline Parse(string value)
  {
    if (TryParse(value, out var result))
      return result!;
    throw new FormatException($"Invalid line spacing format: '{value}'");
  }

  /// <summary>
  /// Attempts to parse a string representation of line spacing into an Interline object.
  /// </summary>
  /// <param name="value">The string representation of line spacing to parse.</param>
  /// <param name="result">When this method returns, contains the parsed Interline object if the parsing succeeded, or null if the parsing failed.</param>
  /// <returns>true if the parsing succeeded; otherwise, false.</returns>
  public static bool TryParse(string? value, out Interline? result)
  {
    result = null;
    if (string.IsNullOrWhiteSpace(value))
      return false;
    var interline = new Interline();
    if (value.Equals("auto", StringComparison.OrdinalIgnoreCase))
    {
      interline.Rule = LineSpacingRule.Auto;
      result = interline;
      return true;
    }
    if (value.StartsWith("exact", StringComparison.OrdinalIgnoreCase))
    {
      var valueStr = value.Substring(5).Trim();
      if (Twips.TryParse(valueStr, out var valExact))
      {
        interline.Distance = valExact;
        interline.Rule = LineSpacingRule.Exact;
        result = interline;
        return true;
      }
    }
    else
    if (value.StartsWith("atLeast", StringComparison.OrdinalIgnoreCase))
    {
      var valueStr = value.Substring(7).Trim();
      if (Twips.TryParse(valueStr, out var valAtLeast))
      {
        interline.Distance = valAtLeast;
        interline.Rule = LineSpacingRule.AtLeast;
        result = interline;
        return true;
      }
    }
    else
    {
      if (Twips.TryParse(value, out var distance))
      {
        interline.Distance = distance;
        result = interline;
        return true;
      }
    }
    return false;

  }
}