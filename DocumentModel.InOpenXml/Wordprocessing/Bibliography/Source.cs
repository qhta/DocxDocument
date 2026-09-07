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
    get => GetStringProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value);
  }

  private string? _Tag;

  /// <summary>
  ///   Gets or sets the type of source (book, journal article, website, etc.).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.SourceType))]
  public SourceType? SourceType
  {
    get => GetValueProperty<SourceType>(ref _SourceType, GetBackstageElement()?.SourceType);
    set => UpdateField(ref _SourceType, value);
  }

  private SourceType? _SourceType;

  /// <summary>
  ///   Gets or sets the title of the source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Title))]
  public string? Title
  {
    get => GetStringProperty(ref _Title, GetBackstageElement()?.Title);
    set => UpdateStringField(ref _Title, value);
  }

  private string? _Title;

  /// <summary>
  ///   Gets or sets the author of the source.
  /// </summary>
  [OpenXmlElement(typeof(DXB.Author))]
  public Contributor? Author { get => _Author; set => UpdateField(ref _Author, value); }

  private Contributor? _Author;

  /// <summary>
  ///   Gets or sets the author(s) of the source.
  /// </summary>
  [OpenXmlElement(typeof(DXB.AuthorList))]
  public Contributors? Authors { get => _Authors; set => UpdateField(ref _Authors, value); }

  private Contributors? _Authors;

  /// <summary>
  ///   Gets or sets the editor(s) of the source.
  /// </summary>
  [OpenXmlElement(typeof(DXB.Editor))]
  public Contributors? Editors { get => _Editors; set => UpdateField(ref _Editors, value); }

  private Contributors? _Editors;

  /// <summary>
  ///   Gets or sets additional contributors (translators, compilers, etc.).
  /// </summary>
  public Contributors? Contributors
  {
    get => _Contributors;
    set => UpdateField(ref _Contributors, value);
  }

  private Contributors? _Contributors;

  /// <summary>
  ///   Gets or sets the year of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Year))]
  public string? Year
  {
    get => GetStringProperty(ref _Year, GetBackstageElement()?.Year);
    set => UpdateStringField(ref _Year, value);
  }

  private string? _Year;

  /// <summary>
  ///   Gets or sets the month of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Month))]
  public string? Month
  {
    get => GetStringProperty(ref _Month, GetBackstageElement()?.Month);
    set => UpdateStringField(ref _Month, value);
  }

  private string? _Month;

  /// <summary>
  ///   Gets or sets the day of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Day))]
  public string? Day
  {
    get => GetStringProperty(ref _Day, GetBackstageElement()?.Day);
    set => UpdateStringField(ref _Day, value);
  }

  private string? _Day;

  /// <summary>
  ///   Gets or sets the publisher name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Publisher))]
  public string? Publisher
  {
    get => GetStringProperty(ref _Publisher, GetBackstageElement()?.Publisher);
    set => UpdateStringField(ref _Publisher, value);
  }

  private string? _Publisher;

  /// <summary>
  ///   Gets or sets the city of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.City))]
  public string? City
  {
    get => GetStringProperty(ref _City, GetBackstageElement()?.City);
    set => UpdateStringField(ref _City, value);
  }

  private string? _City;

  /// <summary>
  ///   Gets or sets the state or province of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.StateProvince))]
  public string? StateProvince
  {
    get => GetStringProperty(ref _StateProvince, GetBackstageElement()?.StateProvince);
    set => UpdateStringField(ref _StateProvince, value);
  }

  private string? _StateProvince;

  /// <summary>
  ///   Gets or sets the country or region of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.CountryRegion))]
  public string? CountryRegion
  {
    get => GetStringProperty(ref _CountryRegion, GetBackstageElement()?.CountryRegion);
    set => UpdateStringField(ref _CountryRegion, value);
  }

  private string? _CountryRegion;

  /// <summary>
  ///   Gets or sets the volume number (for journals, series, etc.).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Volume))]
  public string? Volume
  {
    get => GetStringProperty(ref _Volume, GetBackstageElement()?.Volume);
    set => UpdateStringField(ref _Volume, value);
  }

  private string? _Volume;

  /// <summary>
  ///   Gets or sets the issue number (for journals).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Issue))]
  public string? Issue
  {
    get => GetStringProperty(ref _Issue, GetBackstageElement()?.Issue);
    set => UpdateStringField(ref _Issue, value);
  }

  private string? _Issue;

  /// <summary>
  ///   Gets or sets the page range.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Pages))]
  public string? Pages
  {
    get => GetStringProperty(ref _Pages, GetBackstageElement()?.Pages);
    set => UpdateStringField(ref _Pages, value);
  }

  private string? _Pages;

  /// <summary>
  ///   Gets or sets the edition information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Edition))]
  public string? Edition
  {
    get => GetStringProperty(ref _Edition, GetBackstageElement()?.Edition);
    set => UpdateStringField(ref _Edition, value);
  }

  private string? _Edition;

  /// <summary>
  ///   Gets or sets the URL for electronic sources.
  /// </summary>
  public string? Url { get => _Url; set => UpdateStringField(ref _Url, value); }

  private string? _Url;

  /// <summary>
  ///   Gets or sets the DOI (Digital Object Identifier).
  /// </summary>
  public string? DOI { get => _DOI; set => UpdateStringField(ref _DOI, value); }

  private string? _DOI;

  /// <summary>
  ///   Gets or sets the ISBN (International Standard Book Number).
  /// </summary>
  public string? ISBN { get => _ISBN; set => UpdateStringField(ref _ISBN, value); }

  private string? _ISBN;

  /// <summary>
  ///   Gets or sets the ISSN (International Standard Serial Number).
  /// </summary>
  public string? ISSN { get => _ISSN; set => UpdateStringField(ref _ISSN, value); }

  private string? _ISSN;

  /// <summary>
  ///   Gets or sets the abstract or summary.
  /// </summary>
  public string? Abstract { get => _Abstract; set => UpdateStringField(ref _Abstract, value); }

  private string? _Abstract;

  /// <summary>
  ///   Gets or sets additional comments or notes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Comments))]
  public string? Comments
  {
    get => GetStringProperty(ref _Comments, GetBackstageElement()?.Comments);
    set => UpdateStringField(ref _Comments, value);
  }

  private string? _Comments;

  /// <summary>
  ///   Gets or sets keywords or tags associated with the source.
  /// </summary>
  public string? Keywords { get => _Keywords; set => UpdateStringField(ref _Keywords, value); }

  private string? _Keywords;

  /// <summary>
  ///   Gets or sets the language of the source.
  /// </summary>
  public string? Language { get => _Language; set => UpdateStringField(ref _Language, value); }

  private string? _Language;

  /// <summary>
  ///   Gets or sets whether this source is a corporate author.
  /// </summary>
  public bool? IsCorporateAuthor
  {
    get => _IsCorporateAuthor;
    set => UpdateField(ref _IsCorporateAuthor, value);
  }

  private bool? _IsCorporateAuthor;

  /// <summary>
  ///   Gets or sets the XML representation of the source.
  /// </summary>
  public string? Xml { get => _Xml; set => UpdateStringField(ref _Xml, value); }

  private string? _Xml;
}