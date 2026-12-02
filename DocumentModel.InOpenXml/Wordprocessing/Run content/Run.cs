using System.Text;

using DocumentModel.Math;

using Qhta.OpenXmlTools;

namespace DocumentModel.Wordprocessing;

/// <summary>
///   Defines a region of text with a common set of properties. 
///   A run allows the producer to specify a single set of formatting properties, 
///   applying the same information to all the contents of the run. .
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.AnnotationReferenceMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.Break</description></item>
/// <item><description>DocumentModel.Wordprocessing.CarriageReturn</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.ContinuationSeparatorMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.DayLong</description></item>
/// <item><description>DocumentModel.Wordprocessing.DayShort</description></item>
/// <item><description>DocumentModel.Wordprocessing.DeletedFieldCode</description></item>
/// <item><description>DocumentModel.Wordprocessing.DeletedText</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawing</description></item>
/// <item><description>DocumentModel.Wordprocessing.EmbeddedObject</description></item>
/// <item><description>DocumentModel.Wordprocessing.EndnoteReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.EndnoteReferenceMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.FieldChar</description></item>
/// <item><description>DocumentModel.Wordprocessing.FieldCode</description></item>
/// <item><description>DocumentModel.Wordprocessing.FootnoteReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.FootnoteReferenceMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.LastRenderedPageBreak</description></item>
/// <item><description>DocumentModel.Wordprocessing.MonthLong</description></item>
/// <item><description>DocumentModel.Wordprocessing.MonthShort</description></item>
/// <item><description>DocumentModel.Wordprocessing.NoBreakHyphen</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageNumber</description></item>
/// <item><description>DocumentModel.Wordprocessing.Picture</description></item>
/// <item><description>DocumentModel.Wordprocessing.PositionalTab</description></item>
/// <item><description>DocumentModel.Wordprocessing.Ruby</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunText</description></item>
/// <item><description>DocumentModel.Wordprocessing.SeparatorMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.SoftHyphen</description></item>
/// <item><description>DocumentModel.Wordprocessing.SymbolChar</description></item>
/// <item><description>DocumentModel.Wordprocessing.TabChar</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.YearLong</description></item>
/// <item><description>DocumentModel.Wordprocessing.YearShort</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Run))]
[DataContract]
[XmlRoot("Run", Namespace = "DocumentModel.Wordprocessing")]
[DirectAccess(true)]
[ChildOf(typeof(DMM.Paragraph))]
[ChildOf(typeof(BidirectionalEmbedding))]
[ChildOf(typeof(BidirectionalOverride))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(HyperlinkRuby))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(RubyBase))]
[ChildOf(typeof(RunTrackChangeType))]
[ChildOf(typeof(SimpleField))]
[ChildOf(typeof(SimpleFieldRuby))]
public partial class Run: ModelElementWithItems<DXW.Run>, ITextualElement, ISdtRunContent, IRubyContent,
  IBidirectionalContent, IMathArgumentContent, IChildItem<Paragraph>
{
  /// <summary>
  /// Initializes a new instance of the Run class.
  /// </summary>
  public Run(): base() { }

  /// <summary>
  ///   Revision Identifier for Run Properties
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Run.RsidRunProperties))]
  public HexInt? RsidProps
  {
    get => GetProperty(ref _RsidProps);
    set => SetProperty(ref _RsidProps, value);
  }
  private HexInt? _RsidProps;

  /// <summary>
  ///   Revision Identifier for Run Deletion
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Run.RsidRunDeletion))]
  public HexInt? RsidDel
  {
    get => GetProperty(ref _RsidDel);
    set => SetProperty(ref _RsidDel, value);
  }
  private HexInt? _RsidDel;

  /// <summary>
  ///   Revision Identifier for Run
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Run.RsidRunAddition))]
  public HexInt? RsidAdd
  {
    get => GetProperty(ref _RsidAdd);
    set => SetProperty(ref _RsidAdd, value);
  }
  private HexInt? _RsidAdd;

  /// <summary>
  ///   Specifies a set of run properties which shall be applied to the contents of the parent run 
  ///   after all style formatting has been applied to the text. These properties are defined as direct formatting, 
  ///   since they are directly applied to the run and supersede any formatting from styles..
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Run.RunProperties))]
  public RunProperties? RunProperties
  {
    get => GetProperty(ref _RunProperties);
    set => SetProperty(ref _RunProperties, value);
  }
  private RunProperties? _RunProperties;

  /// <summary>
  /// Updates this run and ensures run properties are preserved on the target OpenXml run.
  /// </summary>
  /// <param name="openXmlObject">Target OpenXml object.</param>
  /// <param name="context">Optional update context.</param>
  /// <returns>True if any update was performed.</returns>
  protected override bool UpdateDataCore(object openXmlObject, object? context)
  {
    var done = false;

    // Ensure run properties are materialized first, before run content synchronization.
    // This keeps w:rPr in place before content nodes such as mc:AlternateContent.
    if (openXmlObject is DXW.Run openXmlRun && RunProperties != null)
    {
      var runPropertiesElement = RunProperties.GetBackstageObject(true);
      if (runPropertiesElement != null)
      {
        // Update existing rPr in place when present to avoid reassignments that can alter child order.
        var targetRunProperties = openXmlRun.RunProperties ?? runPropertiesElement;
        RunProperties.UpdateData(targetRunProperties, context);
        if (openXmlRun.RunProperties == null)
          openXmlRun.RunProperties = targetRunProperties;
        done = true;
      }
    }

    if (base.UpdateDataCore(openXmlObject, context))
      done = true;

    return done;
  }

  /// <summary>
  ///  Checks if the specified OpenXmlElement item is acceptable.
  ///  RunProperties are not accepted as items in the Run's Items collection, as they are handled separately through the RunProperties property.
  /// </summary>
  /// <param name="item"></param>
  /// <returns></returns>
  private bool AcceptSourceItem(DX.OpenXmlElement item)
  {
    return item is not DXW.RunProperties;
  }

  /// <summary>
  /// Gets the source OpenXml elements that are considered acceptable items for the Run's Items collection.
  /// This property filters the elements of the underlying OpenXml Run element,
  /// excluding any elements that are not accepted by the AcceptSourceItem method.
  /// </summary>
  private IEnumerable<DX.OpenXmlElement> SourceElements =>
    GetBackstageObject(true)!.Elements().Where(AcceptSourceItem);

  /// <summary>
  /// Mapping of specific OpenXml element types to their corresponding character representations.
  /// This dictionary is used to translate certain OpenXml elements, such as TabChar, CarriageReturn, NoBreakHyphen, and SoftHyphen,
  /// into their respective character values for text processing and representation.
  /// </summary>
  private static readonly BiDiDictionary<Type, char> _SymbolCharTypesMap = new BiDiDictionary<Type, char>()
  {
    { typeof(DXW.TabChar), '\t' },
    { typeof(DXW.CarriageReturn), '\r' },
    { typeof(DXW.NoBreakHyphen), '\u2011' },
    { typeof(DXW.SoftHyphen), '\u00AD' }
  };

  /// <summary>
  /// The text value represented by this element.
  /// </summary>
  [OpenXmlNotMapped]
  public string? Text
  {
    get => GetText();
    set => SetText(value);
  }

  /// <summary>
  /// Gets the concatenated text content of the run, combining all text elements within the run's items collection.
  /// </summary>
  /// <returns>The concatenated text content of the run.</returns>
  public string GetText()
  {
    var sb = new StringBuilder();
    foreach (var item in SourceElements)
    {
      sb.Append(GetReplacementText(item));
    }
    return sb.ToString();
  }

  /// <summary>
  /// Gets the replacement text for a given OpenXmlElement item. If the item is a textual element, it returns its text content.
  /// For certain special elements, it returns their corresponding character representations.
  /// For other elements, it returns the Unicode object replacement character '\xFFFC'.
  /// </summary>
  /// <param name="item">The OpenXmlElement item for which to get the replacement text.</param>
  /// <returns>The replacement text for the given item.</returns>
  private string GetReplacementText(DX.OpenXmlElement item)
  {
    if (item is DXW.TextType textualElement)
    {
      return textualElement.Text;
    }
    else if (_SymbolCharTypesMap.TryGetValue(item.GetType(), out var c))
    {
      return c.ToString();
    }
    else if (item is DXW.SymbolChar symbolChar)
    {
      var uniChar = new SymbolChar(symbolChar).GetUnicodeChar();
      if (uniChar != null)
        return uniChar!.ToString()!;
      else
        return "\xFFFC";
    }
    else
    {
      return "\xFFFC";
    }
  }

  /// <summary>
  /// Groups the items in the run into contiguous segments of either textual elements or non-textual elements.
  /// </summary>
  private class ElementsGroup: List<DX.OpenXmlElement>
  {
    public bool IsObject { get; init; }
  }

  /// <summary>
  /// Represents a list of ElementsGroup objects along with the count of object groups.
  /// </summary>
  private class ElementsGroups: List<ElementsGroup>
  {
    public int ObjectGroupsCount { get; set; }
  }

  /// <summary>
  /// Groups the characters in a string into contiguous segments of either normal characters or special object characters (represented by '\xFFFC').
  /// </summary>
  private class CharGroup: List<char>
  {
    public bool IsObject { get; init; }
  }

  /// <summary>
  /// Represents a list of character groups (strings) along with the count of object groups.
  /// </summary>
  private class CharsGroups: List<CharGroup>
  {
    public int ObjectGroupsCount { get; set; }
  }

  /// <summary>
  /// Sets the text content of the run. Setting the text will update the underlying OpenXml elements to reflect the new text,
  /// while preserving the structure of non-textual elements (such as drawings) in the run.
  /// If the number of object groups in the existing run elements does not match the number of object groups in the new text,
  /// an InvalidOperationException will be thrown.
  /// </summary>
  /// <param name="value">The text content to set</param>
  public void SetText(string? value)
  {
    if (GetBackstageObject(true) is null)
      throw new InvalidOperationException("The run element can't set textas it has no updatable element.");

    value ??= string.Empty;
    var sourceElements = SourceElements.ToList();
    var elementsGroups = GroupElements(sourceElements);
    var charsGroups = GroupChars(value);
    if (elementsGroups.ObjectGroupsCount != charsGroups.ObjectGroupsCount)
    {
      throw new InvalidOperationException(
        "The number of object groups in the existing run elements does not match the number of object groups in the new text.");
    }
    int elementGroupIndex = 0;
    int charGroupIndex = 0;
    while (elementGroupIndex < elementsGroups.Count && charGroupIndex < charsGroups.Count)
    {
      var elementGroup = elementsGroups[elementGroupIndex];
      var charGroup = charsGroups[charGroupIndex];
      if (elementGroup.IsObject != charGroup.IsObject)
      {
        if (elementGroup.IsObject && !charGroup.IsObject)
        {
          InsertCharGroupBefore(charGroup, elementGroup.First());
          charGroupIndex++;
        }
        else if (!elementGroup.IsObject && charGroup.IsObject)
        {
          RemoveElementGroup(elementGroup);
          elementGroupIndex++;
        }
      }

      // Update the text of the element group with the characters from the char group
      if (!elementGroup.IsObject)
      {
        ReplaceElementGroup(elementGroup, charGroup);
        elementGroupIndex++;
        charGroupIndex++;
      }
      else
      {
        elementGroupIndex++;
        charGroupIndex++;
      }
    }
    while (elementGroupIndex < elementsGroups.Count)
    {
      RemoveElementGroup(elementsGroups[elementGroupIndex]);
      elementGroupIndex++;
    }
    while (charGroupIndex < charsGroups.Count)
    {
      InsertCharGroupBefore(charsGroups[charGroupIndex], null);
      charGroupIndex++;
    }

    // Clear the cached items collection to ensure it reflects the updated state
    _Items = null;
  }

  /// <summary>
  /// Groups the provided items into contiguous segments of either textual and symbol elements or non-textual elements.
  /// </summary>
  /// <param name="items">The items to group.</param>
  /// <returns>A list of grouped items.</returns>
  private ElementsGroups GroupElements(IEnumerable<DX.OpenXmlElement> items)
  {
    var groups = new ElementsGroups();
    ElementsGroup? currentGroup = null;
    foreach (var item in items)
    {
      if (GetReplacementText(item) != "\xFFFC")
      {
        if (currentGroup == null || currentGroup.IsObject)
        {
          currentGroup = new ElementsGroup { IsObject = false };
          groups.Add(currentGroup);
        }
        currentGroup.Add(item);
      }
      else
      {
        if (currentGroup == null || !currentGroup.IsObject)
        {
          groups.ObjectGroupsCount++;
          currentGroup = new ElementsGroup { IsObject = true };
          groups.Add(currentGroup);
        }
        currentGroup.Add(item);
      }
    }
    return groups;
  }

  /// <summary>
  /// Groups the provided items into contiguous segments of normal characters and special object characters (represented by '\xFFFC').
  /// </summary>
  /// <param name="chars">The characters to group.</param>
  /// <returns>A list of grouped characters.</returns>
  private CharsGroups GroupChars(IEnumerable<char> chars)
  {
    var groups = new CharsGroups();
    CharGroup? currentGroup = null;
    foreach (var c in chars)
    {
      var isObjectChar = c == '\xFFFC';
      if (currentGroup == null || currentGroup.IsObject != isObjectChar)
      {
        if (isObjectChar)
        {
          groups.ObjectGroupsCount++;
        }
        currentGroup = new CharGroup { IsObject = isObjectChar };
        groups.Add(currentGroup);
      }
      currentGroup.Add(c);
    }
    return groups;
  }

  /// <summary>
  /// Removes all elements in the specified ElementsGroup from the underlying OpenXml structure.
  /// </summary>
  /// <param name="elementGroup">The group of elements to remove.</param>
  private void RemoveElementGroup(ElementsGroup elementGroup)
  {
    foreach (var element in elementGroup)
    {
      element.Remove();
    }
  }

  /// <summary>
  /// Inserts a new CharGroup before the specified reference element in the underlying OpenXml structure.
  /// </summary>
  /// <param name="charGroup">The group of characters to insert.</param>
  /// <param name="referenceElement">The reference element before which the charGroup will be inserted. If null, the charGroup will be appended at the end.</param>
  private void InsertCharGroupBefore(CharGroup charGroup, DX.OpenXmlElement? referenceElement)
  {
    var textElement = CreateTextElements(charGroup);
    if (referenceElement != null)
    {
      foreach (var element in textElement)
      {
        referenceElement.InsertBeforeSelf(element);
      }
    }
    else
    {
      var updatableElement = GetBackstageObject(true)!;
      foreach (var element in textElement)
      {
        // Assuming there's a method to append elements at the end of the parent
        updatableElement.AppendChild(element);
      }
    }
  }

  /// <summary>
  /// Replaces the text of the specified ElementsGroup with the characters from the provided CharGroup.
  /// </summary>
  /// <param name="elementGroup">The group of elements to be replaced.</param>
  /// <param name="charGroup">The group of characters to replace the elements with.</param>
  private void ReplaceElementGroup(ElementsGroup elementGroup, CharGroup charGroup)
  {
    var textElement = CreateTextElements(charGroup);
    InsertCharGroupBefore(charGroup, elementGroup.FirstOrDefault());
    RemoveElementGroup(elementGroup);
  }

  /// <summary>
  /// Creates a list of OpenXml elements based on the provided CharGroup.
  /// If the CharGroup contains normal characters, they are combined into a single Text element.
  /// Special object characters are converted into their corresponding OpenXml elements.
  /// </summary>
  /// <param name="charGroup">The group of characters to convert into OpenXml elements.</param>
  /// <returns>A list of OpenXml elements representing the characters in the charGroup.</returns>
  private List<DX.OpenXmlElement> CreateTextElements(CharGroup charGroup)
  {
    var elements = new List<DX.OpenXmlElement>();
    var sb = new StringBuilder();
    string s;
    foreach (var c in charGroup)
    {
      if (_SymbolCharTypesMap.TryGetValue1(c, out var symbolType))
      {
        s = sb.ToString();
        if (!string.IsNullOrEmpty(s))
        {
          elements.Add(new DXW.Text(s));
        }
        sb.Clear();
        var newSymbol = (DX.OpenXmlElement)Activator.CreateInstance(symbolType)!;
        elements.Add(newSymbol);
      }
      else
      {
        sb.Append(c);
      }
    }
    s = sb.ToString();
    if (!string.IsNullOrEmpty(s))
    {
      elements.Add(new DXW.Text(s));
    }
    return elements;
  }

}

