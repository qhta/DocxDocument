namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the properties of a glossary document entry (DocPart) in a WordprocessingML document.
/// This class provides properties for entry name, associated style, categorization, types, behaviors, description, and unique identifier, enabling advanced management, classification, and configuration of reusable document parts such as building blocks and autotext entries.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Behaviors</description></item>
/// <item><description>DocumentModel.Wordprocessing.Category</description></item>
/// <item><description>DocumentModel.Wordprocessing.DocPartName</description></item>
/// <item><description>DocumentModel.Wordprocessing.DocPartTypes</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.DocPartProperties))]
[DataContract]
[XmlRoot("DocPartProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocPart))]
public partial class DocPartProperties : ModelElement<DXW.DocPartProperties>
{
  /// <summary>
  /// Entry name, specifying the unique identifier or display name for the glossary document entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartProperties.DocPartName))]
  public DocPartName? DocPartName
  {
    get => GetProperty<DocPartName>(ref _DocPartName, GetBackstageObject()?.DocPartName);
    set => SetProperty(ref _DocPartName, value);
  }
  private DocPartName? _DocPartName;

  /// <summary>
  /// Associated paragraph style name for the entry, linking the entry to a specific style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartProperties.StyleId))]
  public string? StyleId
  {
    get => GetProperty(ref _StyleId, GetBackstageObject()?.StyleId);
    set => SetProperty(ref _StyleId, value);
  }
  private string? _StyleId;

  /// <summary>
  /// Entry categorization, specifying the category and gallery for the entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartProperties.Category))]
  public Category? Category
  {
    get => GetProperty<Category>(ref _Category, GetBackstageObject()?.Category);
    set => SetProperty(ref _Category, value);
  }
  private Category? _Category;

  /// <summary>
  /// Entry types, specifying the types of document parts represented by the entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartProperties.DocPartTypes))]
  public DocPartTypes? DocPartTypes
  {
    get => GetProperty<DocPartTypes>(ref _DocPartTypes, GetBackstageObject()?.DocPartTypes);
    set => SetProperty(ref _DocPartTypes, value);
  }
  private DocPartTypes? _DocPartTypes;

  /// <summary>
  /// Entry insertion behaviors, specifying how the entry behaves when inserted into a document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartProperties.Behaviors))]
  public Behaviors? Behaviors
  {
    get => GetProperty<Behaviors>(ref _Behaviors, GetBackstageObject()?.Behaviors);
    set => SetProperty(ref _Behaviors, value);
  }
  private Behaviors? _Behaviors;

  /// <summary>
  /// Description for the entry, providing additional information or context.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartProperties.Description))]
  public string? Description
  {
    get => GetProperty(ref _Description, GetBackstageObject()?.Description);
    set => SetProperty(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  /// Unique identifier for the entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartProperties.DocPartId))]
  public string? DocPartId
  {
    get => GetProperty(ref _DocPartId, GetBackstageObject()?.DocPartId);
    set => SetProperty(ref _DocPartId, value);
  }
  private string? _DocPartId;
}
