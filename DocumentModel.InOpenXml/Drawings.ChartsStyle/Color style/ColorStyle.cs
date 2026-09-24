namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Describes a color style configuration for chart elements, supporting various color models and style variations.
/// </summary>
[DataContract]
[XmlRoot("ColorStyle", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class ColorStyle: ModelElement<DXO13DCS.ColorStyle>
{
  /// <summary>
  /// Method used to apply the color style to chart elements.
  /// </summary>
  public string? Method
  {
    get => GetProperty(ref _Method);
    set => SetProperty(ref _Method, value);
  }
  private string? _Method;
  /// <summary>
  /// Unique identifier for the color style.
  /// </summary>
  public UInt32? Id
  {
    get => GetProperty(ref _Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;
  /// <summary>
  /// Color used in the color style.
  /// </summary>
  public DMD.ColorType? Color { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Collection of color style variations for additional customization.
  /// </summary>
  public ColorStyleVariations? ColorStyleVariations
  {
    get => GetProperty(ref _ColorStyleVariations);
    set => SetProperty(ref _ColorStyleVariations, value);
  }
  private ColorStyleVariations? _ColorStyleVariations;
}