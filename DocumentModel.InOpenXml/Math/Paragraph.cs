namespace DocumentModel.Math;
/// <summary>
///   This element specifies a math paragraph, or display math zone, 
///   that contains one or more oMath elements that are in display mode. 
///   The oMath containers of a display math zone are not themselves considered inline math zones.
/// </summary>
[OpenXmlType(typeof(DXM.Paragraph))]
[XmlRoot("Paragraph", Namespace = "DocumentModel.Math")]
[DataContract]
[DirectAccess]
[ContentProperty(nameof(Items))]
public partial class Paragraph : ModelElement<DXM.Paragraph>, ICommonMathContent
{

  /// <summary>
  ///   Office Math Paragraph Properties.
  /// </summary>
  [OpenXmlProperty(nameof(DXM.Paragraph.ParagraphProperties))]
  public ParagraphProperties? ParagraphProperties
  {
    get => _ParagraphProperties ??= (ParagraphProperties?)GetProperty<ParagraphProperties?>(GetBackstageElement()?.ParagraphProperties);
    set => UpdateField(ref _ParagraphProperties, value, nameof(ParagraphProperties));
  }
  private ParagraphProperties? _ParagraphProperties;

  /// <summary>
  ///  Collection of Paragraph items, which can include various mathematical elements.
  /// </summary>
  public ContentItemsCollection Items => _Items ??= new ContentItemsCollection(this, GetBackstageElement());

  private ContentItemsCollection? _Items;


  /// <summary>
  /// Adds a new ModelElement to the paragraph's items collection.
  /// </summary>
  /// <param name="element">The ModelElement to add to the paragraph's items collection.</param>
  public void Add(ModelElement element)
  {
    Items.AddModelElement(element);
  }
}