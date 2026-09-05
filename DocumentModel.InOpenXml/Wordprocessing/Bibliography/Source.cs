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
    get => _Tag ??= GetStringProperty(GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value, nameof(Tag));
  }

  private string? _Tag;

  /// <summary>
  ///   Gets or sets the type of source (book, journal article, website, etc.).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.SourceType))]
  public SourceType? SourceType
  {
    get => _SourceType ??= GetValueProperty<SourceType>(GetBackstageElement()?.SourceType);
    set => UpdateField(ref _SourceType, value, nameof(SourceType));
  }

  private SourceType? _SourceType;

  /// <summary>
  ///   Gets or sets the title of the source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Title))]
  public string? Title
  {
    get => _Title ??= GetStringProperty(GetBackstageElement()?.Title);
    set => UpdateStringField(ref _Title, value, nameof(Title));
  }

  private string? _Title;

  /// <summary>
  ///   Gets or sets the author(s) of the source.
  /// </summary>
  public Contributors? Authors { get => _Authors; set => UpdateField(ref _Authors, value, nameof(Authors)); }

  private Contributors? _Authors;

  /// <summary>
  ///   Gets or sets the editor(s) of the source.
  /// </summary>
  public Contributors? Editors { get => _Editors; set => UpdateField(ref _Editors, value, nameof(Editors)); }

  private Contributors? _Editors;

  /// <summary>
  ///   Gets or sets additional contributors (translators, compilers, etc.).
  /// </summary>
  public Contributors? Contributors
  {
    get => _Contributors;
    set => UpdateField(ref _Contributors, value, nameof(Contributors));
  }

  private Contributors? _Contributors;

  /// <summary>
  ///   Gets or sets the year of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Year))]
  public string? Year
  {
    get => _Year ??= GetStringProperty(GetBackstageElement()?.Year);
    set => UpdateStringField(ref _Year, value, nameof(Year));
  }

  private string? _Year;

  /// <summary>
  ///   Gets or sets the month of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Month))]
  public string? Month
  {
    get => _Month ??= GetStringProperty(GetBackstageElement()?.Month);
    set => UpdateStringField(ref _Month, value, nameof(Month));
  }

  private string? _Month;

  /// <summary>
  ///   Gets or sets the day of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Day))]
  public string? Day
  {
    get => _Day ??= GetStringProperty(GetBackstageElement()?.Day);
    set => UpdateStringField(ref _Day, value, nameof(Day));
  }

  private string? _Day;

  /// <summary>
  ///   Gets or sets the publisher name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Publisher))]
  public string? Publisher
  {
    get => _Publisher ??= GetStringProperty(GetBackstageElement()?.Publisher);
    set => UpdateStringField(ref _Publisher, value, nameof(Publisher));
  }

  private string? _Publisher;

  /// <summary>
  ///   Gets or sets the city of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.City))]
  public string? City
  {
    get => _City ??= GetStringProperty(GetBackstageElement()?.City);
    set => UpdateStringField(ref _City, value, nameof(City));
  }

  private string? _City;

  /// <summary>
  ///   Gets or sets the state or province of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.StateProvince))]
  public string? StateProvince
  {
    get => _StateProvince ??= GetStringProperty(GetBackstageElement()?.StateProvince);
    set => UpdateStringField(ref _StateProvince, value, nameof(StateProvince));
  }

  private string? _StateProvince;

  /// <summary>
  ///   Gets or sets the country or region of publication.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.CountryRegion))]
  public string? CountryRegion
  {
    get => _CountryRegion ??= GetStringProperty(GetBackstageElement()?.CountryRegion);
    set => UpdateStringField(ref _CountryRegion, value, nameof(CountryRegion));
  }

  private string? _CountryRegion;

  /// <summary>
  ///   Gets or sets the volume number (for journals, series, etc.).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Volume))]
  public string? Volume
  {
    get => _Volume ??= GetStringProperty(GetBackstageElement()?.Volume);
    set => UpdateStringField(ref _Volume, value, nameof(Volume));
  }

  private string? _Volume;

  /// <summary>
  ///   Gets or sets the issue number (for journals).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Issue))]
  public string? Issue
  {
    get => _Issue ??= GetStringProperty(GetBackstageElement()?.Issue);
    set => UpdateStringField(ref _Issue, value, nameof(Issue));
  }

  private string? _Issue;

  /// <summary>
  ///   Gets or sets the page range.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Pages))]
  public string? Pages
  {
    get => _Pages ??= GetStringProperty(GetBackstageElement()?.Pages);
    set => UpdateStringField(ref _Pages, value, nameof(Pages));
  }

  private string? _Pages;

  /// <summary>
  ///   Gets or sets the edition information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Edition))]
  public string? Edition
  {
    get => _Edition ??= GetStringProperty(GetBackstageElement()?.Edition);
    set => UpdateStringField(ref _Edition, value, nameof(Edition));
  }

  private string? _Edition;

  /// <summary>
  ///   Gets or sets the URL for electronic sources.
  /// </summary>
  public string? Url { get => _Url; set => UpdateStringField(ref _Url, value, nameof(Url)); }

  private string? _Url;

  /// <summary>
  ///   Gets or sets the date the source was accessed (for electronic sources).
  /// </summary>
  public DateTime? AccessDate { get => _AccessDate; set => UpdateField(ref _AccessDate, value, nameof(AccessDate)); }

  private DateTime? _AccessDate;

  /// <summary>
  ///   Gets or sets the DOI (Digital Object Identifier).
  /// </summary>
  public string? DOI { get => _DOI; set => UpdateStringField(ref _DOI, value, nameof(DOI)); }

  private string? _DOI;

  /// <summary>
  ///   Gets or sets the ISBN (International Standard Book Number).
  /// </summary>
  public string? ISBN { get => _ISBN; set => UpdateStringField(ref _ISBN, value, nameof(ISBN)); }

  private string? _ISBN;

  /// <summary>
  ///   Gets or sets the ISSN (International Standard Serial Number).
  /// </summary>
  public string? ISSN { get => _ISSN; set => UpdateStringField(ref _ISSN, value, nameof(ISSN)); }

  private string? _ISSN;

  /// <summary>
  ///   Gets or sets the abstract or summary.
  /// </summary>
  public string? Abstract { get => _Abstract; set => UpdateStringField(ref _Abstract, value, nameof(Abstract)); }

  private string? _Abstract;

  /// <summary>
  ///   Gets or sets additional comments or notes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXB.Source.Comments))]
  public string? Comments
  {
    get => _Comments ??= GetStringProperty(GetBackstageElement()?.Comments);
    set => UpdateStringField(ref _Comments, value, nameof(Comments));
  }

  private string? _Comments;

  /// <summary>
  ///   Gets or sets keywords or tags associated with the source.
  /// </summary>
  public string? Keywords { get => _Keywords; set => UpdateStringField(ref _Keywords, value, nameof(Keywords)); }

  private string? _Keywords;

  /// <summary>
  ///   Gets or sets the language of the source.
  /// </summary>
  public string? Language { get => _Language; set => UpdateStringField(ref _Language, value, nameof(Language)); }

  private string? _Language;

  /// <summary>
  ///   Gets or sets whether this source is a corporate author.
  /// </summary>
  public bool? IsCorporateAuthor
  {
    get => _IsCorporateAuthor;
    set => UpdateField(ref _IsCorporateAuthor, value, nameof(IsCorporateAuthor));
  }

  private bool? _IsCorporateAuthor;

  /// <summary>
  ///   Gets or sets the XML representation of the source.
  /// </summary>
  public string? Xml { get => _Xml; set => UpdateStringField(ref _Xml, value, nameof(Xml)); }

  private string? _Xml;
}