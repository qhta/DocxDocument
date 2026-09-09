namespace DocumentModel.Drawings;

/// <summary>
/// Represents a color that references a theme color scheme with optional transformations.
/// This class enables dynamic color theming in Word documents by referencing colors from the 
/// document's theme (e.g., Accent1, Dark1, Light2) rather than using fixed RGB values.
/// When the document theme changes, scheme colors automatically update to match the new theme.
/// </summary>
[OpenXmlType(typeof(DXD.SchemeColor))]
[DataContract]
[XmlRoot("SchemeColor", Namespace = "DocumentModel.Drawings")]
public partial class SchemeColor: DrawingsColorBase<DXD.SchemeColor>, IDrawingColor
{

  /// <summary>
  /// Gets or sets the scheme color identifier that references a specific color role in the document theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.SchemeColor.Val))]
  public SchemeColors? Index
  {
    get => GetProperty(ref _index, GetBackstageElement()?.Val); 
    set => SetProperty(ref _index, value);
  }
  private SchemeColors? _index;

  /// <summary>
  /// Gets or sets the last known RGB color value for the scheme color.
  /// </summary>
  public HexColor? LastColor 
  { 
    get => _LastColor ??= GetColorScheme(); 
    set => SetProperty(ref _LastColor, value);
  }
  private HexColor? _LastColor;

  /// <summary>
  /// Gets the actual RGB color value for the scheme color based on the current document theme.
  /// </summary>
  /// <returns></returns>
  private HexColor? GetColorScheme()
  {
    DMD.ColorType? colorScheme = null;
    if (this.Index is not null)
      colorScheme = (this as ModelElement)?.ParentDocument?.Theme?.ThemeElements?.ColorScheme?.GetColor(this.Index.Value);
    return (colorScheme as IColor)?.ARGB ^ 0xFF000000;

  }
}