namespace DocumentModel.Drawings;
/// <summary>
///   Abstract base class for font scheme definitions in DrawingML, providing configuration for Latin, East Asian, and complex script fonts, as well as supplemental fonts and extensibility.
///   Used to define font mappings for different language scripts in document themes and styles.
/// </summary>
public abstract partial class SchemeFont<T> : ModelElement<T> where T : DXD.FontCollectionType
{
  /// <summary>
  ///   TextFormat configuration for Latin script text (e.g., English and other languages based on Latin alphabet).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LatinFont))]
  public TextFontType? LatinFont
  {
    get => GetProperty(ref _LatinFont);
    set { value?.SetBackstageObjectType(typeof(DXD.LatinFont)); SetProperty(ref _LatinFont, value); }
  }

  private TextFontType? _LatinFont;

  /// <summary>
  ///   TextFormat configuration for East Asian script text (e.g., Chinese, Japanese, Korean).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EastAsianFont))]
  public TextFontType? EastAsianFont 
  {
    get => GetProperty(ref _EastAsianFont);
    set { value?.SetBackstageObjectType(typeof(DXD.EastAsianFont)); SetProperty(ref _EastAsianFont, value); }
  }
  private TextFontType? _EastAsianFont;

  /// <summary>
  ///   TextFormat configuration for complex script text (e.g., Arabic, Hebrew, South Asian scripts).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ComplexScriptFont))]
  public TextFontType? ComplexScriptFont 
  {
    get => GetProperty(ref _ComplexScriptFont);
    set { value?.SetBackstageObjectType(typeof(DXD.ComplexScriptFont)); SetProperty(ref _ComplexScriptFont, value); }
  }
  private TextFontType? _ComplexScriptFont;

  /// <summary>
  ///   Collection of supplemental fonts for additional language and script support beyond the primary font definitions.
  /// </summary>
  [OpenXmlUpdateData(nameof(UpdateSupplementalFonts))]
  [OpenXmlLoadData(nameof(LoadSupplementalFonts))]

  public SupplementalFonts? SupplementalFonts
  {
    get => _SupplementalFonts ??= new SupplementalFonts(this, GetBackstageObject(true));
    set => SetProperty(ref _SupplementalFonts, value);
  }
  private SupplementalFonts? _SupplementalFonts;

  /// <summary>
  ///  Updates the supplemental fonts collection in the OpenXml element based on the current state of the SupplementalFonts property in the model. This method is called during the update process to synchronize the model with the underlying OpenXml representation.
  /// </summary>
  /// <param name="openXmlElement"></param>
  public void UpdateSupplementalFonts(DX.OpenXmlElement openXmlElement)
  {
    var fonts = SupplementalFonts?.ToArray();
    openXmlElement.RemoveAllChildren<DXD.SupplementalFont>();
    if (fonts == null)
      return;
    if (fonts.Length > 0)
    {
      foreach (var modelItem in fonts)
      {
        var openXmlItem = OpenXmlModelConverter.ConvertTo(modelItem, typeof(DXD.SupplementalFont));
        if (openXmlItem is DXD.SupplementalFont supplementalFont)
          openXmlElement.AppendChild(supplementalFont);
      }
    }
  }

  /// <summary>
  /// Creates a supplemental font collection from the children of the specified Open XML element.
  /// </summary>
  /// <param name="openXmlElement">The font collection element to load.</param>
  public object? LoadSupplementalFonts(DX.OpenXmlElement openXmlElement)
  {
    var fonts = new SupplementalFonts();
    foreach (var openXmlItem in openXmlElement.Elements<DXD.SupplementalFont>())
    {
      var supplementalFont = (DMD.SupplementalFont)OpenXmlModelConverter.ConvertFrom(openXmlItem.CloneNode(true), typeof(DMD.SupplementalFont))!;
      fonts.Add(supplementalFont);
    }
    return fonts;
  }
  /// <summary>
  ///   List of extension elements for the scheme font, supporting extensibility and application-specific font data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList 
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}