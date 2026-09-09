namespace DocumentModel.Drawings;
/// <summary>
///   Represents a list style, including default and per-level paragraph formatting for multi-level lists.
/// </summary>
[DataContract]
[XmlRoot("ListStyle", Namespace = "DocumentModel.Drawings")]
public partial class ListStyle : ModelElement<DXD.ListStyle>, IExtendableElement
{
  /// <summary>
  ///   Default paragraph style for the list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? DefaultParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _DefaultParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _DefaultParagraphProperties, value);
  }
  private ParagraphProperties? _DefaultParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 1.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level1ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level1ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level1ParagraphProperties, value);
  }
  private ParagraphProperties? _Level1ParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 2.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level2ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level2ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level2ParagraphProperties, value);
  }
  private ParagraphProperties? _Level2ParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 3.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level3ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level3ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level3ParagraphProperties, value);
  }
  private ParagraphProperties? _Level3ParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 4.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level4ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level4ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level4ParagraphProperties, value);
  }
  private ParagraphProperties? _Level4ParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 5.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level5ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level5ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level5ParagraphProperties, value);
  }
  private ParagraphProperties? _Level5ParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 6.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level6ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level6ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level6ParagraphProperties, value);
  }
  private ParagraphProperties? _Level6ParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 7.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level7ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level7ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level7ParagraphProperties, value);
  }
  private ParagraphProperties? _Level7ParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 8.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level8ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level8ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level8ParagraphProperties, value);
  }
  private ParagraphProperties? _Level8ParagraphProperties;

  /// <summary>
  ///   Paragraph style for list level 9.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ParagraphProperties))]
  public ParagraphProperties? Level9ParagraphProperties
  {
    get => GetElement<ParagraphProperties?, DXW.ParagraphProperties>(ref _Level9ParagraphProperties, GetBackstageElement());
    set => SetProperty(ref _Level9ParagraphProperties, value);
  }
  private ParagraphProperties? _Level9ParagraphProperties;

  /// <summary>
  /// List of extension properties for the list style, used for extensibility scenarios.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("ExtensionList")]
  public ExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList, GetBackstageElement(), "ExtensionList");
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}