namespace DocumentModel.Wordprocessing;

/// <summary>
///   Represents a bibliographic source (reference).
/// </summary>
[OpenXmlType(typeof(DXB.Source))]
[DataContract]
[XmlRoot("Source", Namespace = "DocumentModel.Wordprocessing")]
public partial class Source: ModelElement<DXB.Source>
{
  /// <summary>
  ///   Gets or sets the unique identifier (tag) for the source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Tag))]
  public string? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private string? _Tag;

  /// <summary>
  ///   Gets or sets the type of source (book, journal article, website, etc.).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.SourceType))]
  public SourceType? SourceType
  {
    get => GetProperty<SourceType>(ref _SourceType, GetBackstageElement()?.SourceType);
    set => SetProperty(ref _SourceType, value);
  }
  private SourceType? _SourceType;

  /// <summary>
  ///   Gets or sets the title of the source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageElement()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   Gets or sets the author of the source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXB.Author))]
  public Contributor? Author
  {
    get => GetElement<Contributor?, DXB.Author>(ref _Author, GetBackstageElement());
    set => SetProperty(ref _Author, value);
  }
  private Contributor? _Author;

  /// <summary>
  ///   Gets or sets the author(s) of the source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXB.AuthorList))]
  public Contributors? Authors
  {
    get => GetElement<Contributors?, DXB.AuthorList>(ref _Authors, GetBackstageElement());
    set => SetProperty(ref _Authors, value);
  }
  private Contributors? _Authors;

  /// <summary>
  ///   Gets or sets the editor(s) of the source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXB.Editor))]
  public Contributors? Editors
  {
    get => GetElement<Contributors?, DXB.Editor>(ref _Editors, GetBackstageElement());
    set => SetProperty(ref _Editors, value);
  }
  private Contributors? _Editors;

  ///// <summary>
  /////   Gets or sets additional contributors (translators, compilers, etc.).
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DMW.Contributor))]
  //public Contributors? Contributors
  //{
  //  get => GetElement<Contributors?, DXB.Contributors>(ref _Contributors, GetBackstageElement());
  //  set => SetProperty(ref _Contributors, value);
  //}
  //private Contributors? _Contributors;

  /// <summary>
  ///   Gets or sets the year of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Year))]
  public string? Year
  {
    get => GetProperty(ref _Year, GetBackstageElement()?.Year);
    set => SetProperty(ref _Year, value);
  }
  private string? _Year;

  /// <summary>
  ///   Gets or sets the month of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Month))]
  public string? Month
  {
    get => GetProperty(ref _Month, GetBackstageElement()?.Month);
    set => SetProperty(ref _Month, value);
  }
  private string? _Month;

  /// <summary>
  ///   Gets or sets the day of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Day))]
  public string? Day
  {
    get => GetProperty(ref _Day, GetBackstageElement()?.Day);
    set => SetProperty(ref _Day, value);
  }
  private string? _Day;

  /// <summary>
  ///   Gets or sets the publisher name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Publisher))]
  public string? Publisher
  {
    get => GetProperty(ref _Publisher, GetBackstageElement()?.Publisher);
    set => SetProperty(ref _Publisher, value);
  }
  private string? _Publisher;

  /// <summary>
  ///   Gets or sets the city of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.City))]
  public string? City
  {
    get => GetProperty(ref _City, GetBackstageElement()?.City);
    set => SetProperty(ref _City, value);
  }
  private string? _City;

  /// <summary>
  ///   Gets or sets the state or province of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.StateProvince))]
  public string? StateProvince
  {
    get => GetProperty(ref _StateProvince, GetBackstageElement()?.StateProvince);
    set => SetProperty(ref _StateProvince, value);
  }
  private string? _StateProvince;

  /// <summary>
  ///   Gets or sets the country or region of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.CountryRegion))]
  public string? CountryRegion
  {
    get => GetProperty(ref _CountryRegion, GetBackstageElement()?.CountryRegion);
    set => SetProperty(ref _CountryRegion, value);
  }
  private string? _CountryRegion;

  /// <summary>
  ///   Gets or sets the volume number (for journals, series, etc.).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Volume))]
  public string? Volume
  {
    get => GetProperty(ref _Volume, GetBackstageElement()?.Volume);
    set => SetProperty(ref _Volume, value);
  }
  private string? _Volume;

  /// <summary>
  ///   Gets or sets the issue number (for journals).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Issue))]
  public string? Issue
  {
    get => GetProperty(ref _Issue, GetBackstageElement()?.Issue);
    set => SetProperty(ref _Issue, value);
  }
  private string? _Issue;

  /// <summary>
  ///   Gets or sets the page range.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Pages))]
  public string? Pages
  {
    get => GetProperty(ref _Pages, GetBackstageElement()?.Pages);
    set => SetProperty(ref _Pages, value);
  }
  private string? _Pages;

  /// <summary>
  ///   Gets or sets the edition information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Edition))]
  public string? Edition
  {
    get => GetProperty(ref _Edition, GetBackstageElement()?.Edition);
    set => SetProperty(ref _Edition, value);
  }
  private string? _Edition;

  /// <summary>
  ///   Gets or sets the URL for electronic sources.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.UrlString))]
  public string? Url
  {
    get => GetProperty(ref _Url, GetBackstageElement()?.UrlString);
    set => SetProperty(ref _Url, value);
  }
  private string? _Url;

  /// <summary>
  ///   Gets or sets the DOI (Digital Object Identifier).
  /// </summary>
  [OpenXmlNotMapped]
  public string? DOI
  {
    get => _DOI;
    set => SetProperty(ref _DOI, value);
  }
  private string? _DOI;

  /// <summary>
  ///   Gets or sets the ISBN (International Standard Book Number).
  /// </summary>
  [OpenXmlNotMapped]
  public string? ISBN
  {
    get => _ISBN;
    set => SetProperty(ref _ISBN, value);
  }
  private string? _ISBN;

  /// <summary>
  ///   Gets or sets the ISSN (International Standard Serial Number).
  /// </summary>
  [OpenXmlNotMapped]
  public string? ISSN
  {
    get => _ISSN;
    set => SetProperty(ref _ISSN, value);
  }
  private string? _ISSN;

  /// <summary>
  ///   Gets or sets the abstract or summary.
  /// </summary>
  [OpenXmlNotMapped]
  public string? Abstract
  {
    get => _Abstract;
    set => SetProperty(ref _Abstract, value);
  }
  private string? _Abstract;

  /// <summary>
  ///   Gets or sets additional comments or notes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Comments))]
  public string? Comments
  {
    get => GetProperty(ref _Comments, GetBackstageElement()?.Comments);
    set => SetProperty(ref _Comments, value);
  }
  private string? _Comments;

  /// <summary>
  ///   Gets or sets keywords or tags associated with the source.
  /// </summary>
  [OpenXmlNotMapped]
  public string? Keywords
  {
    get => _Keywords;
    set => SetProperty(ref _Keywords, value);
  }
  private string? _Keywords;

  /// <summary>
  ///   Gets or sets the language of the source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.LcId))]
  public string? Language
  {
    get => GetProperty(ref _Language, GetBackstageElement()?.LcId);
    set => SetProperty(ref _Language, value);
  }
  private string? _Language;

  /// <summary>
  ///   Gets or sets whether this source is a corporate author.
  /// </summary>
  [OpenXmlNotMapped]
  public bool? IsCorporateAuthor
  {
    get => _IsCorporateAuthor;
    set => SetProperty(ref _IsCorporateAuthor, value);
  }
  private bool? _IsCorporateAuthor;

  /// <summary>
  ///   Gets or sets the XML representation of the source.
  /// </summary>
  [OpenXmlNotMapped]
  public string? Xml
  {
    get => _Xml;
    set => SetProperty(ref _Xml, value);
  }
  private string? _Xml;
}