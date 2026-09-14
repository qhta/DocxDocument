namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the page margin settings for a section in a Wordprocessing document.
/// This class provides properties for top, right, bottom, left margins, header and footer spacing, and gutter spacing, enabling advanced configuration of page layout and printing options.
/// </summary>
[OpenXmlType(typeof(DXW.PageMargin))]
[DataContract]
[XmlRoot("PageMargin", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class PageMargin: ModelElement<DXW.PageMargin>, ISectionPropertiesContent
{
  /// <summary>
  /// Top margin spacing for the page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Top))]
  public Twips? Top
  {
    get => GetProperty<Twips>(ref _Top, GetBackstageObject()?.Top);
    set => SetProperty(ref _Top, value);
  }
  private Twips? _Top;

  /// <summary>
  /// Right margin spacing for the page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Right))]
  public Twips? Right
  {
    get => GetProperty<Twips>(ref _Right, GetBackstageObject()?.Right);
    set => SetProperty(ref _Right, value);
  }
  private Twips? _Right;

  /// <summary>
  /// Bottom margin spacing for the page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Bottom))]
  public Twips? Bottom
  {
    get => GetProperty<Twips>(ref _Bottom, GetBackstageObject()?.Bottom);
    set => SetProperty(ref _Bottom, value);
  }
  private Twips? _Bottom;

  /// <summary>
  /// Left margin spacing for the page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Left))]
  public Twips? Left
  {
    get => GetProperty<Twips>(ref _Left, GetBackstageObject()?.Left);
    set => SetProperty(ref _Left, value);
  }
  private Twips? _Left;

  /// <summary>
  /// Spacing to the top of the header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Header))]
  public Twips? Header
  {
    get => GetProperty<Twips>(ref _Header, GetBackstageObject()?.Header);
    set => SetProperty(ref _Header, value);
  }
  private Twips? _Header;

  /// <summary>
  /// Spacing to the bottom of the footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Footer))]
  public Twips? Footer
  {
    get => GetProperty<Twips>(ref _Footer, GetBackstageObject()?.Footer);
    set => SetProperty(ref _Footer, value);
  }
  private Twips? _Footer;

  /// <summary>
  /// Page gutter spacing, specifying additional space for binding.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageMargin.Gutter))]
  public Twips? Gutter
  {
    get => GetProperty<Twips>(ref _Gutter, GetBackstageObject()?.Gutter);
    set => SetProperty(ref _Gutter, value);
  }
  private Twips? _Gutter;
}