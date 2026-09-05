namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents web page settings for a Wordprocessing document.
/// This class provides properties for framesets, div elements, encoding, browser optimization, VML reliance, PNG support, CSS usage, file organization, file naming, display settings, and target screen size, enabling advanced configuration and management of web publishing options.
/// </summary>
[OpenXmlType(typeof(DXW.WebSettings))]
[DataContract]
[XmlRoot("WebSettings", Namespace = "DocumentModel.Wordprocessing")]
public partial class WebSettings : ModelElement<DXW.WebSettings>
{
  /// <summary>
  /// Frameset configuration for the web page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.Frameset))]
  public Frameset? Frameset
  {
    get => GetProperty<Frameset>(ref _Frameset, GetBackstageElement()?.Frameset);
    set => UpdateField(ref _Frameset, value);
  }
  private Frameset? _Frameset;

  /// <summary>
  /// Collection of div elements for the web page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.Divs))]
  public DivElements? Divs
  {
    get => GetProperty<DivElements>(ref _Divs, GetBackstageElement()?.Divs);
    set => UpdateField(ref _Divs, value);
  }
  private DivElements? _Divs;

  /// <summary>
  /// Web page encoding, specifying the character encoding used for the web page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.WebPageEncoding))]
  public string? WebPageEncoding
  {
    get => GetStringProperty(ref _WebPageEncoding, GetBackstageElement()?.WebPageEncoding);
    set => UpdateStringField(ref _WebPageEncoding, value);
  }
  private string? _WebPageEncoding;

  /// <summary>
  /// Indicates whether the web page is optimized for browser display.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.OptimizeForBrowser))]
  public bool? OptimizeForBrowser
  {
    get => GetValueProperty<bool>(ref _OptimizeForBrowser, GetBackstageElement()?.OptimizeForBrowser);
    set => UpdateField(ref _OptimizeForBrowser, value);
  }
  private bool? _OptimizeForBrowser;

  /// <summary>
  /// Indicates whether VML (Vector Markup Languages) is relied upon for web page rendering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.RelyOnVML))]
  public bool? RelyOnVML
  {
    get => GetValueProperty<bool>(ref _RelyOnVML, GetBackstageElement()?.RelyOnVML);
    set => UpdateField(ref _RelyOnVML, value);
  }
  private bool? _RelyOnVML;

  /// <summary>
  /// Indicates whether PNG images are allowed in the web page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.AllowPNG))]
  public bool? AllowPNG
  {
    get => GetValueProperty<bool>(ref _AllowPNG, GetBackstageElement()?.AllowPNG);
    set => UpdateField(ref _AllowPNG, value);
  }
  private bool? _AllowPNG;

  /// <summary>
  /// Indicates whether CSS is not relied upon for web page formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.DoNotRelyOnCSS))]
  public bool? DoNotRelyOnCSS
  {
    get => GetValueProperty<bool>(ref _DoNotRelyOnCSS, GetBackstageElement()?.DoNotRelyOnCSS);
    set => UpdateField(ref _DoNotRelyOnCSS, value);
  }
  private bool? _DoNotRelyOnCSS;

  /// <summary>
  /// Indicates whether the web page should not be saved as a single file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.DoNotSaveAsSingleFile))]
  public bool? DoNotSaveAsSingleFile
  {
    get => GetValueProperty<bool>(ref _DoNotSaveAsSingleFile, GetBackstageElement()?.DoNotSaveAsSingleFile);
    set => UpdateField(ref _DoNotSaveAsSingleFile, value);
  }
  private bool? _DoNotSaveAsSingleFile;

  /// <summary>
  /// Indicates whether the web page should not be organized in a folder.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.DoNotOrganizeInFolder))]
  public bool? DoNotOrganizeInFolder
  {
    get => GetValueProperty<bool>(ref _DoNotOrganizeInFolder, GetBackstageElement()?.DoNotOrganizeInFolder);
    set => UpdateField(ref _DoNotOrganizeInFolder, value);
  }
  private bool? _DoNotOrganizeInFolder;

  /// <summary>
  /// Indicates whether long file names should not be used for web page resources.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.DoNotUseLongFileNames))]
  public bool? DoNotUseLongFileNames
  {
    get => GetValueProperty<bool>(ref _DoNotUseLongFileNames, GetBackstageElement()?.DoNotUseLongFileNames);
    set => UpdateField(ref _DoNotUseLongFileNames, value);
  }
  private bool? _DoNotUseLongFileNames;

  /// <summary>
  /// Pixels per inch setting for the web page, specifying display resolution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.PixelsPerInch))]
  public int? PixelsPerInch
  {
    get => GetValueProperty<int>(ref _PixelsPerInch, GetBackstageElement()?.PixelsPerInch);
    set => UpdateField(ref _PixelsPerInch, value);
  }
  private int? _PixelsPerInch;

  /// <summary>
  /// Target screen size for the web page, specifying the intended display dimensions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.TargetScreenSize))]
  public TargetScreenSize? TargetScreenSize
  {
    get => GetValueProperty<TargetScreenSize>(ref _TargetScreenSize, GetBackstageElement()?.TargetScreenSize);
    set => UpdateField(ref _TargetScreenSize, value);
  }
  private TargetScreenSize? _TargetScreenSize;
}