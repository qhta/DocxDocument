namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the page margin settings for a section in a Wordprocessing document.
/// This class provides properties for top, right, bottom, left margins, header and footer spacing, and gutter spacing, enabling advanced configuration of page layout and printing options.
/// </summary>
[OpenXmlType(typeof(DXW.PageMargin))]
[DataContract]
[XmlRoot("PageMargin", Namespace = "DocumentModel.Wordprocessing")]
public partial class PageMargin: ModelElement<DXW.PageMargin>, ISectionPropertiesContent
{
  /// <summary>
  /// Top margin spacing for the page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Top))]
  public Twips? Top
  {
    get => _Top ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Top);
    set => UpdateField(ref _Top, value, nameof(Top));
  }

  private Twips? _Top;

  /// <summary>
  /// Right margin spacing for the page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Right))]
  public Twips? Right
  {
    get => _Right ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Right);
    set => UpdateField(ref _Right, value, nameof(Right));
  }

  private Twips? _Right;

  /// <summary>
  /// Bottom margin spacing for the page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Bottom))]
  public Twips? Bottom
  {
    get => _Bottom ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Bottom);
    set => UpdateField(ref _Bottom, value, nameof(Bottom));
  }

  private Twips? _Bottom;

  /// <summary>
  /// Left margin spacing for the page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Left))]
  public Twips? Left
  {
    get => _Left ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Left);
    set => UpdateField(ref _Left, value, nameof(Left));
  }

  private Twips? _Left;

  /// <summary>
  /// Spacing to the top of the header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Header))]
  public Twips? Header
  {
    get => _Header ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Header);
    set => UpdateField(ref _Header, value, nameof(Header));
  }

  private Twips? _Header;

  /// <summary>
  /// Spacing to the bottom of the footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Footer))]
  public Twips? Footer
  {
    get => _Footer ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Footer);
    set => UpdateField(ref _Footer, value, nameof(Footer));
  }

  private Twips? _Footer;

  /// <summary>
  /// Page gutter spacing, specifying additional space for binding.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Gutter))]
  public Twips? Gutter
  {
    get => _Gutter ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Gutter);
    set => UpdateField(ref _Gutter, value, nameof(Gutter));
  }

  private Twips? _Gutter;
}