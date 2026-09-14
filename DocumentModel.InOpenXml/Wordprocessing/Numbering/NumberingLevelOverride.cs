namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents an optional override applied to one or more levels from the abstract numbering definition for a given numbering definition instance in a WordprocessingML document.
/// Each instance of this element overrides the appearance and behavior of a specific numbering level definition within the abstract numbering definition, enabling advanced customization of list and outline numbering.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.NumberingLevel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.LevelOverride))]
[DataContract]
[XmlRoot("NumberingLevelOverride", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(NumberingInstance))]
public partial class NumberingLevelOverride: ModelElement<DXW.LevelOverride>
{
  /// <summary>
  /// Numbering level ID, specifying the zero-based index of the level being overridden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LevelOverride.LevelIndex))]
  [Required]
  public NumLevel? LevelIndex
  {
    get => GetProperty<NumLevel>(ref _LevelIndex, GetBackstageObject()?.LevelIndex);
    set => SetProperty(ref _LevelIndex, value);
  }
  private NumLevel? _LevelIndex;

  /// <summary>
  /// Starting value override for the numbering level, specifying a new starting value for the overridden level.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LevelOverride.StartOverrideNumberingValue))]
  public Int32? StartOverrideNumberingValue
  {
    get => GetProperty<int>(ref _StartOverrideNumberingValue, GetBackstageObject()?.StartOverrideNumberingValue);
    set => SetProperty(ref _StartOverrideNumberingValue, value);
  }
  private Int32? _StartOverrideNumberingValue;

  /// <summary>
  /// Numbering level override definition, providing the set of properties that override the abstract numbering definition for this level.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LevelOverride.Level))]
  public NumberingLevel? Level
  {
    get => GetProperty<NumberingLevel>(ref _Level, GetBackstageObject()?.Level);
    set => SetProperty(ref _Level, value);
  }
  private NumberingLevel? _Level;
}
