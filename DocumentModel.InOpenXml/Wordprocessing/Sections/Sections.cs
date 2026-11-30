namespace DocumentModel.Wordprocessing;
/// <summary>
///   Collection of sections in a Word document.
/// </summary>
[DataContract]
[XmlRoot("Sections", Namespace = "DocumentModel.Wordprocessing")]
[LazyLoad(true)]
[DirectAccess(false)]
public partial class Sections : ModelElementCollection<Section>
{

  /// <summary>
  /// Creates a new instance of the Sections class with the specified parent element.
  /// </summary>
  /// <param name="parent">The parent ModelElement that owns this collection. It must implement IStory interface.</param>
  public Sections(ModelElement parent): base(parent, parent.GetBackstageObject(false) as DX.OpenXmlElement)
  {
  }

  /// <summary>
  /// BackstageObject == null ignored
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public override bool IsLazyLoadEnabled => true;

  /// <summary>
  /// Gets the collection of content items from the parent IStory element, which is used to manage and synchronize the sections in this collection.
  /// </summary>
  public ContentItemsCollection? ParentItemsCollection => (Parent as IStory)?.Items;

  /// <summary>
  /// Enumerates the sections in the collection lazily, loading them from the parent IStory element as needed.
  /// </summary>
  /// <returns>yield return each Section in the collection.</returns>
  /// <exception cref="InvalidOperationException">Thrown when the parent does not implement IStory interface.</exception>
  protected override IEnumerable<Section> EnumerateLazy()
  {
    if (IsLazyLoadEnabled && !IsLoading && !IsLoaded)
    {
      SetIsLoading(true);
      if (Parent is IStory modelBody)
      {
        foreach (var item in modelBody.Items)
        {
          if (item is Paragraph paragraph && paragraph.ParagraphProperties?.SectionProperties is SectionProperties sectionProperties)
          {
            var section = new Section((Parent as ModelElement)!, sectionProperties);
            Add(section);
            yield return section;
          }
          else if (item is SectionProperties lastSectionProperties)
          {
            var section = new Section((Parent as ModelElement)!, lastSectionProperties);
            Add(section);
            yield return section;

            break;
          }
        }
        SetIsLoading(false);
        SetIsLoaded(true);
        yield break;
      }
      throw new InvalidOperationException("Parent must implement IStory interface.");
    }
    foreach (var section in base.Items)
    {
      yield return section;
    }
  }

  /// <summary>
  /// Tries to lazy load sections from the parent IStory element up to the specified index.
  /// If the sections are already loaded or loading, it will not perform any action.
  /// It returns true if all sections up to the specified index are loaded; otherwise, false.
  /// </summary>
  /// <param name="untilIndex">The index up to which sections should be lazy loaded.</param>
  /// <returns>True if all sections up to the specified index are loaded; otherwise, false.</returns>
  public override bool TryLazyLoad(int untilIndex)
  {
    if (IsLazyLoadEnabled && !IsLoading && !IsLoaded)
    {
      //Debug.WriteLine($"TryLazyLoad ({untilIndex}) begin");
      SetIsLoading(true);
      OpenXmlModelConverter.Init();
      var sourceCollection = SourceCollection;
      if (sourceCollection is null)
        throw new InvalidOperationException("Can't lazy load data because the source collection is null.");
      //Debug.WriteLine($"Lazy loading data for {GetType().Name}");

      int alreadyLoaded = base.Items.Count;

      var sourceArray = sourceCollection.Where(AcceptSourceItem).Skip(alreadyLoaded).ToArray();
      int i;
      for (i = 0; i < sourceArray.Length; i++)
      {
        int justLoading = alreadyLoaded + i;
        if (justLoading > untilIndex)
          break;
        var openXmlItem = sourceArray[i];
        var modelItemType = GetTargetModelItemType(openXmlItem);
        Debug.Assert(modelItemType != null, "modelItemType should not be null");
        //Debug.WriteLine($"TryLazyLoad {openXmlItem.LocalName}, {modelItemType}, {justLoading}");
        var modelItem = OpenXmlModelConverter.ConvertFrom(openXmlItem, modelItemType);
        if (modelItem is Section item)
        {
          Add(item);
        }
        else
        {
          throw new InvalidOperationException($"Failed to convert OpenXmlElement {openXmlItem} to {modelItemType.Name}");
        }
      }
      SetIsLoading(false);
      SetIsLoaded(i == sourceArray.Length);
      //Debug.WriteLine($"TryLazyLoad return {IsLoaded}");
    }
    return IsLoaded;
  }

  /// <summary>
  /// Loads the sections from the parent IStory element.
  /// It iterates through the paragraphs of the parent and creates Section objects for each paragraph that has SectionProperties defined.
  /// At the end, it recognized the last SectionProperties element as a section if it exists.
  /// </summary>
  /// <returns>true if the data was loaded successfully; otherwise, false.</returns>
  public override bool LoadBackstageData(object? context)
  {
    if (Parent is IStory modelBody)
    {
      foreach (var item in modelBody.Items)
      {
        if (item is Paragraph paragraph)
        {
          if (paragraph.ParagraphProperties?.SectionProperties is SectionProperties sectionProperties)
          {
            var section = new Section((Parent as ModelElement)!, sectionProperties);
            Add(section);
          }
        }
        else if (item is SectionProperties lastSectionProperties)
        {
          var section = new Section((Parent as ModelElement)!, lastSectionProperties);
          Add(section);
          break;
        }
      }
      return true;

    }
    return false;
  }

  /// <summary>
  /// Accepts only paragraphs with section properties or section properties themselves.
  /// </summary>
  /// <param name="item"></param>
  /// <returns></returns>
  public override bool AcceptSourceItem(DX.OpenXmlElement item) => item is DXW.Paragraph paragraph && paragraph.ParagraphProperties?.SectionProperties != null || item is DXW.SectionProperties;

  /// <summary>
  /// Sections cannot be updated directly; this method is not implemented and will throw a NotImplementedException if called.
  /// </summary>
  /// <returns></returns>
  /// <exception cref="NotImplementedException"></exception>
  public override bool UpdateBackstageObject(object? context = null)
  {
    throw new NotImplementedException();
  }
}