namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents web page settings for a Wordprocessing document.
/// This class provides properties for framesets, div elements, encoding, browser optimization, VML reliance, PNG support, CSS usage, file organization, file naming, display settings, and target screen size, enabling advanced configuration and management of web publishing options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Frameset</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.WebSettings))]
[DataContract]
[XmlRoot("WebSettings", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class WebSettings : ModelElement<DXW.WebSettings>
{
  /// <summary>
  /// Frameset configuration for the web page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.Frameset))]
  public Frameset? Frameset
  {
    get => GetProperty<Frameset>(ref _Frameset, GetBackstageObject()?.Frameset);
    set => SetProperty(ref _Frameset, value);
  }
  private Frameset? _Frameset;

  /// <summary>
  /// Collection of div elements for the web page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.Divs))]
  public Div? Divs
  {
    get => GetProperty<Div>(ref _Divs, GetBackstageObject()?.Divs);
    set => SetProperty(ref _Divs, value);
  }
  private Div? _Divs;

  /// <summary>
  /// Web page encoding, specifying the character encoding used for the web page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.WebPageEncoding))]
  public string? WebPageEncoding
  {
    get => GetProperty(ref _WebPageEncoding, GetBackstageObject()?.WebPageEncoding);
    set => SetProperty(ref _WebPageEncoding, value);
  }
  private string? _WebPageEncoding;

  /// <summary>
  /// Indicates whether the web page is optimized for browser display.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.OptimizeForBrowser))]
  public bool? OptimizeForBrowser
  {
    get => GetProperty<bool>(ref _OptimizeForBrowser, GetBackstageObject()?.OptimizeForBrowser);
    set => SetProperty(ref _OptimizeForBrowser, value);
  }
  private bool? _OptimizeForBrowser;

  /// <summary>
  /// Indicates whether VML (Vector Markup Languages) is relied upon for web page rendering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.RelyOnVML))]
  public bool? RelyOnVML
  {
    get => GetProperty<bool>(ref _RelyOnVML, GetBackstageObject()?.RelyOnVML);
    set => SetProperty(ref _RelyOnVML, value);
  }
  private bool? _RelyOnVML;

  /// <summary>
  /// Indicates whether PNG images are allowed in the web page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.AllowPNG))]
  public bool? AllowPNG
  {
    get => GetProperty<bool>(ref _AllowPNG, GetBackstageObject()?.AllowPNG);
    set => SetProperty(ref _AllowPNG, value);
  }
  private bool? _AllowPNG;

  /// <summary>
  /// Indicates whether CSS is not relied upon for web page formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.DoNotRelyOnCSS))]
  public bool? DoNotRelyOnCSS
  {
    get => GetProperty<bool>(ref _DoNotRelyOnCSS, GetBackstageObject()?.DoNotRelyOnCSS);
    set => SetProperty(ref _DoNotRelyOnCSS, value);
  }
  private bool? _DoNotRelyOnCSS;

  /// <summary>
  /// Indicates whether the web page should not be saved as a single file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.DoNotSaveAsSingleFile))]
  public bool? DoNotSaveAsSingleFile
  {
    get => GetProperty<bool>(ref _DoNotSaveAsSingleFile, GetBackstageObject()?.DoNotSaveAsSingleFile);
    set => SetProperty(ref _DoNotSaveAsSingleFile, value);
  }
  private bool? _DoNotSaveAsSingleFile;

  /// <summary>
  /// Indicates whether the web page should not be organized in a folder.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.DoNotOrganizeInFolder))]
  public bool? DoNotOrganizeInFolder
  {
    get => GetProperty<bool>(ref _DoNotOrganizeInFolder, GetBackstageObject()?.DoNotOrganizeInFolder);
    set => SetProperty(ref _DoNotOrganizeInFolder, value);
  }
  private bool? _DoNotOrganizeInFolder;

  /// <summary>
  /// Indicates whether long file names should not be used for web page resources.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.DoNotUseLongFileNames))]
  public bool? DoNotUseLongFileNames
  {
    get => GetProperty<bool>(ref _DoNotUseLongFileNames, GetBackstageObject()?.DoNotUseLongFileNames);
    set => SetProperty(ref _DoNotUseLongFileNames, value);
  }
  private bool? _DoNotUseLongFileNames;

  /// <summary>
  /// Pixels per inch setting for the web page, specifying display resolution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.PixelsPerInch))]
  public int? PixelsPerInch
  {
    get => GetProperty<int>(ref _PixelsPerInch, GetBackstageObject()?.PixelsPerInch);
    set => SetProperty(ref _PixelsPerInch, value);
  }
  private int? _PixelsPerInch;

  /// <summary>
  /// Target screen size for the web page, specifying the intended display dimensions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.WebSettings.TargetScreenSize))]
  public TargetScreenSize? TargetScreenSize
  {
    get => GetProperty<TargetScreenSize>(ref _TargetScreenSize, GetBackstageObject()?.TargetScreenSize);
    set => SetProperty(ref _TargetScreenSize, value);
  }
  private TargetScreenSize? _TargetScreenSize;
}
