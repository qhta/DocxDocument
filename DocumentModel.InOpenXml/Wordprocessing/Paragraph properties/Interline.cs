namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the spacing settings between lines in a paragraph for a WordprocessingML document.
/// This class provides properties for specifying the spacing value and the rule used to determine line spacing, enabling advanced control over paragraph layout and readability.
/// </summary>
[DataContract]
[XmlRoot("Interline", Namespace = "DocumentModel.Wordprocessing")]
[SimpleType]
public partial class Interline : ModelElement<DXW.SpacingBetweenLines>
{

  /// <summary>
  /// Raw copy fields.
  /// </summary>
  /// <param name="otherInstance"></param>
  public override void CopyFrom(ModelElement otherInstance)
  {
    if (otherInstance is Interline other)
    {
      _Distance = other._Distance;
      _Rule = other._Rule;
    }
  }

  /// <summary>
  /// Spacing between lines in the paragraph, specified in twentieths of a point or as a multiple of line height.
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
  /// Type of spacing rule applied between lines (e.g., auto, exact, at least, multiple).
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public LineSpacingRule? Rule
  {
    get => _Rule;
    set => SetProperty(ref _Rule, value);
  }
  private LineSpacingRule? _Rule;

  /// <summary>
  /// Returns a string representation of the Interline object, reflecting the line spacing rule and distance in a human-readable format.
  /// </summary>
  /// <returns>"auto" if the rule is auto, exact {distance}, at least {distance}, or just {distance} if no rule is specified.</returns>
  public override string? ToString()
  {
    List<string> ss = new List<string>();
    if (Rule == LineSpacingRule.Auto)
      ss.Add("auto");
    var distanceStr = Distance != null ? Distance.ToString(MeasureUnit.Points) : string.Empty;
    if (Rule == LineSpacingRule.Exact)
      ss.Add($"exact");
    if (Rule == LineSpacingRule.AtLeast)
      ss.Add($"atLeast");
    if (Distance != null)
      ss.Add($"{distanceStr}");
    return ss.Count > 0 ? string.Join(" ", ss) : null;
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
  /// <param name="str">The string representation of line spacing to parse.</param>
  /// <param name="result">When this method returns, contains the parsed Interline object if the parsing succeeded, or null if the parsing failed.</param>
  /// <returns>true if the parsing succeeded; otherwise, false.</returns>
  public static bool TryParse(string? str, out Interline? result)
  {
    result = null;
    if (string.IsNullOrWhiteSpace(str))
      return false;
    var interline = new Interline();
    if (str.StartsWith("auto", StringComparison.OrdinalIgnoreCase))
    {
      interline.Rule = LineSpacingRule.Auto;
      result = interline;
      str = str.Substring(4).Trim();
    }
    else
    if (str.StartsWith("exact", StringComparison.OrdinalIgnoreCase))
    {
      var valueStr = str.Substring(5).Trim();
      if (Twips.TryParse(valueStr, out var valExact))
      {
        interline.Distance = valExact;
        interline.Rule = LineSpacingRule.Exact;
        result = interline;
        str = str.Substring(5).Trim();
      }
    }
    else
    if (str.StartsWith("atLeast", StringComparison.OrdinalIgnoreCase))
    {
      var valueStr = str.Substring(7).Trim();
      if (Twips.TryParse(valueStr, out var valAtLeast))
      {
        interline.Distance = valAtLeast;
        interline.Rule = LineSpacingRule.AtLeast;
        result = interline;
        str = str.Substring(7).Trim();

      }
    }
    if (str!="")
    {
      if (Twips.TryParse(str, out var distance))
      {
        interline.Distance = distance;
        result = interline;
      }
    }
    return result!=null;
  }
}