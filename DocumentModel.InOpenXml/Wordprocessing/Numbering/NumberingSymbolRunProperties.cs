namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents run properties for numbering symbols in a WordprocessingML document.
/// This class extends <see cref = "BaseRunProperties{T}"/> and provides additional properties for complex script and right-to-left text formatting, enabling advanced control over the appearance of numbering symbols in lists and outlines.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.EastAsianLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.FitText</description></item>
/// <item><description>DocumentModel.Wordprocessing.Languages</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunFonts</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.Underline</description></item>
/// <item><description>DocumentModel.Wordprocessing.WordColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.NumberingSymbolRunProperties))]
[DataContract]
[XmlRoot("NumberingSymbolRunProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(NumberingLevel))]
public partial class NumberingSymbolRunProperties : BaseRunProperties<DXW.NumberingSymbolRunProperties>
{
  /// <summary>
  /// Indicates whether the contents of this run are treated as complex script text regardless of their Unicode character values when determining formatting.
  /// </summary>
  public bool? ComplexScript
  {
    get => GetProperty(ref _ComplexScript);
    set => SetProperty(ref _ComplexScript, value);
  }
  private bool? _ComplexScript;
  /// <summary>
  /// Indicates whether the contents of this run have right-to-left characteristics.
  /// </summary>
  public bool? RightToLeftText
  {
    get => GetProperty(ref _RightToLeftText);
    set => SetProperty(ref _RightToLeftText, value);
  }
  private bool? _RightToLeftText;
}
