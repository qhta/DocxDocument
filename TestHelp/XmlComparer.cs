#nullable enable
using System.Diagnostics;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;

using DocumentFormat.OpenXml.Vml.Spreadsheet;

namespace TestHelp;

/// <summary>
/// Where to add the comment in the XML element when reporting differences.
/// </summary>
public enum WhereToAdd
{
  /// <summary>
  /// Add before tested element.
  /// </summary>
  Before,
  /// <summary>
  /// Add as first child of tested element.
  /// </summary>
  FirstItem,
  /// <summary>
  /// Add as last child of tested element.
  /// </summary>
  LastItem,
  /// <summary>
  /// Add after tested element.
  /// </summary>
  After
}

/// <summary>
/// Entry representing a difference found during XML comparison.
/// </summary>
public class DiffEntry
{
  /// <summary>
  /// Root element of the current comparison context, if applicable. It is used to copy namespace attributes when writing the diff entry.
  /// </summary>
  public XElement? RootElement { get; set; } = null!;

  /// <summary>
  /// Head element of the current comparison context, if applicable. It is used to show at the beginning of the diff entry when writing the diff entry.
  /// </summary>
  public XElement? HeadElement { get; set; } = null!;

  /// <summary>
  /// Group element of the current comparison context. It is used to group diff entries. Only the last entry is written.
  /// </summary>
  public XElement GroupElement { get; set; } = null!;

  /// <summary>
  /// Test element being compared. It is used to add comments describing the difference when writing the diff entry.
  /// </summary>
  public XElement TestElement { get; set; } = null!;

  /// <summary>
  /// The message describing the difference.
  /// </summary>
  public string Message { get; set; } = null!;

  /// <summary>
  /// Gets or sets the line number in the test XML file where the difference was detected.
  /// </summary>
  public int? TestFileLineNumber { get; set; }

  /// <summary>
  /// Where to add the comment in the XML element when reporting differences.
  /// </summary>
  public WhereToAdd WhereToAdd { get; set; }

}

/// <summary>
/// Represents a collection of differences found during XML comparison.
/// </summary>
public class Differences : List<DiffEntry>
{

}

/// <summary>
/// Provides functionality to compare two XML files and report differences.
/// </summary>
public class XmlComparer
{

  /// <summary>
  /// Gets the name of the test XML file being compared.
  /// </summary>
  public string TestFileName { get; private set; } = null!;
  /// <summary>
  /// Gets the name of the valid XML file being compared.
  /// </summary>  
  public string ValidFileName { get; private set; } = null!;

  /// <summary>
  /// Specifies whether to ignore the order of elements during comparison.
  /// </summary>
  public bool CheckElementsOrder { get; set; } = true;

  public int HeadLevel;
  private int Level;

  private XElement? TestRoot;
  private XElement? ValidRoot;
  private readonly string[] IdAttributes = ["ID", "key"];
  private readonly Differences diffEntries = new();
  private bool _verbose;
  private int elementsChecked = 0;


  /// <summary>
  /// Compares two XML files and reports differences.
  /// </summary>
  /// <param name="testFileName">The path to the test XML file.</param>
  /// <param name="validFileName">The path to the valid XML file.</param>
  /// <param name="verbose">If true, enables verbose output to console.</param>
  /// <param name="differences">The collection of differences found during the comparison.</param>
  /// <returns>True if the XML files are identical; otherwise, false.</returns>
  public bool CompareXmlFiles(string testFileName, string validFileName, bool verbose, out Differences? differences)
  {
    differences = null;
    _verbose = verbose;
    TestFileName = testFileName;
    ValidFileName = validFileName;

    var testXml = XDocument.Load(testFileName, LoadOptions.SetLineInfo);
    var validXml = XDocument.Load(validFileName, LoadOptions.SetLineInfo);
    TestRoot = testXml.Document?.Root;
    ValidRoot = validXml.Document?.Root;
    if (TestRoot == null || ValidRoot == null)
      return false;

    var ok = true;
    if (TestRoot.Name != ValidRoot.Name)
    {
      EmitDiffEntry(TestRoot, TestRoot, TestRoot,
        $"Element {TestRoot.GetStartTag()} should be a {ValidRoot.GetStartTag()}", WhereToAdd.Before);
      ok = false;
    }
    if (ok)
      if (!CompareXmlElements(TestRoot, null, TestRoot, ValidRoot))
        ok = false;
    if (!ok)
    {
      differences = diffEntries;
    }
    return ok;
  }

  /// <summary>
  /// Compares two XML elements and their attributes, child elements, and values recursively.
  /// </summary>
  /// <param name="headElement">The head element of the current comparison context.</param>
  /// <param name="groupElement">The name of the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="validElement">The XML element from the valid file.</param>
  /// <returns>True if the XML elements are identical; otherwise, false.</returns>
  private bool CompareXmlElements(XElement headElement, XElement? groupElement, XElement testElement, XElement validElement)
  {
    if (_verbose)
    {
      Console.WriteLine($"{new string(' ', Level * 2)}Comparing {validElement.GetStartTag()}");
    }
    else
    {
      if (elementsChecked % 1000 == 0)
        Console.Write(".");
      elementsChecked++;
    }
    Level++;

    if (Level == HeadLevel)
      headElement = validElement;
    // ReSharper disable once ReplaceWithSingleAssignment.True
    var ok = true;
    if (!CompareAttributes(headElement, groupElement, testElement, validElement))
      ok = false;
    if (!CompareChildElementsOrder(headElement, groupElement, testElement, validElement))
      ok = false;
    Level--;
    return ok;
  }

  /// <summary>
  /// Compares attributes of two XML elements and reports differences.
  /// </summary>
  /// <param name="headElement">The head element of the current comparison context.</param>
  /// <param name="groupElement">The name of the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="validElement">The XML element from the valid file.</param>
  /// <returns>True if the attributes are identical; otherwise, false.</returns>
  private bool CompareAttributes(XElement headElement, XElement? groupElement, XElement testElement, XElement validElement)
  {
    bool ok = true;
    var validAttributes = validElement.Attributes().ToList();
    var testAttributes = testElement.Attributes().ToList();
    foreach (var validAttribute in validAttributes)
    {
      var testAttribute = testAttributes.FirstOrDefault(a => a.Name == validAttribute.Name);
      if (testAttribute == null)
      {
        if (testElement == TestRoot || !validAttribute.IsNamespaceDeclaration)
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testElement, $"Missing attribute {validAttribute}",
            WhereToAdd.FirstItem);
          ok = false;
        }
      }
      else if (testAttribute.Value.Replace("\x0A", "") != validAttribute.Value.Replace("\x0A", ""))
      {
        if (!(testAttribute.Value == "false" && (validAttribute.Value == "0" || validAttribute.Value == "f" || validAttribute.Value == "off")
           || (testAttribute.Value == "true" && (validAttribute.Value == "1" || validAttribute.Value == "t" || validAttribute.Value == "on"))))
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testElement, $"Attribute {testAttribute} should be {validAttribute}", WhereToAdd.FirstItem);
          ok = false;
        }
      }
    }

    foreach (var testAttribute in testAttributes)
    {
      var validAttribute = validAttributes.FirstOrDefault(a => a.Name == testAttribute.Name);
      if (validAttribute == null)
      {
        // ignore xml:space="preserve"
        if (!(testAttribute.Name == XNamespace.Xml + "space" && testAttribute.Value == "preserve"
              || testAttribute.Value == "1" || testAttribute.Value == "on"))
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testElement, $"Excessive attribute {testAttribute}", WhereToAdd.FirstItem);
          ok = false;
        }
      }
    }
    return ok;
  }

  ///// <summary>
  ///// Compares child elements of two XML elements ignoring their order. Reports differences, including missing or excessive elements.
  ///// </summary>
  ///// <param name="headElement">The head element of the current comparison context.</param>
  ///// <param name="groupElement">The name of the group to which the elements belong.</param>
  ///// <param name="testElement">The XML element from the test file.</param>
  ///// <param name="validElement">The XML element from the valid file.</param>
  ///// <returns>True if the child elements are identical; otherwise, false.</returns>
  //private bool CompareChildElementsIgnoringOrder(XElement headElement, XElement? groupElement, XElement testElement, XElement validElement)
  //{
  //  bool ok = true;
  //  var validElementsGrouping = validElement.Elements().GroupBy(item => item.Name).ToDictionary(item => item.Key);
  //  var testElementsGrouping = testElement.Elements().GroupBy(item => item.Name).ToDictionary(item => item.Key);

  //  foreach (var validElementGroup in validElementsGrouping)
  //  {
  //    var validItem = validElementGroup.Value.First();

  //    if (!testElementsGrouping.TryGetValue(validElementGroup.Key, out var testElementsGroup))
  //    {
  //      if (groupElement == null)
  //        groupElement = testElement.Parent ?? testElement;
  //      EmitDiffEntry(headElement, groupElement, testElement, $"Missing element {validItem.GetStartTag()}",
  //        WhereToAdd.Before);
  //      ok = false;
  //      continue;
  //    }

  //    var validElements = validElementGroup.Value.ToArray();
  //    var testElements = testElementsGroup!.ToArray();
  //    for (int i = 0; i < validElements.Count(); i++)
  //    {
  //      validItem = validElements[i];
  //      if (i >= testElements.Count())
  //      {
  //        if (groupElement == null)
  //          groupElement = testElement.Parent ?? testElement;
  //        EmitDiffEntry(headElement, groupElement, testElement, $"Missing element {validItem.GetStartTag()}", WhereToAdd.LastItem);
  //        ok = false;
  //        continue;
  //      }
  //      var testItem = testElements[i];

  //      foreach (var idAttrib in IdAttributes)
  //      {
  //        string? validID = validItem.Attribute(idAttrib)?.Value;
  //        if (validID != null)
  //        {
  //          testItem = testElement.XPathSelectElement($"{validItem}[@{idAttrib}='{validID}']");
  //          if (testItem == null)
  //          {
  //            if (groupElement == null)
  //              groupElement = testElement.Parent ?? testElement;
  //            EmitDiffEntry(headElement, groupElement, testElement, $"Missing element with ID={validID}", WhereToAdd.LastItem);
  //            ok = false;
  //          }
  //          break;
  //        }
  //      }

  //      if (testItem!.NodeType != validItem.NodeType)
  //      {
  //        if (groupElement == null)
  //          groupElement = testElement.Parent ?? testElement;
  //        EmitDiffEntry(headElement, groupElement, testElement,
  //          $"Different tag type: {testItem.GetStartTag()} should be {validItem.NodeType}", WhereToAdd.Before);
  //        ok = false;
  //        continue;
  //      }

  //      if (!CompareXmlElements(headElement, groupElement, testItem, validItem))
  //      {
  //        ok = false;
  //        continue;
  //      }
  //    }
  //    if (testElements.Count() > validElements.Count())
  //    {
  //      if (groupElement == null)
  //        groupElement = testElement.Parent ?? testElement;
  //      var firstExtraElement = testElements[validElements.Count()];

  //      EmitDiffEntry(headElement, groupElement, firstExtraElement, $"Excessive element {firstExtraElement.GetStartTag()}", WhereToAdd.Before);
  //      ok = false;
  //    }
  //    testElementsGrouping.Remove(validElementGroup.Key);
  //  }

  //  if (testElementsGrouping.Any())
  //  {
  //    var firstExtraElement = testElementsGrouping.FirstOrDefault().Value.FirstOrDefault();
  //    if (firstExtraElement != null)
  //    {
  //      EmitDiffEntry(headElement, testElement, firstExtraElement, $"Excessive element {firstExtraElement.GetStartTag()}", WhereToAdd.Before);
  //      ok = false;
  //    }
  //  }

  //  if (validElement.Nodes().FirstOrDefault()?.NodeType == XmlNodeType.Text && testElement.Value != validElement.Value)
  //  {
  //    EmitDiffEntry(headElement, testElement, testElement, $"{testElement.GetStartTag()} value should be {validElement.GetStartTag()}   ", WhereToAdd.Before);
  //    ok = false;
  //  }

  //  return ok;
  //}


  /// <summary>
  /// Compares child elements order of two XML elements. Run only if CompareChildElementIgnoringOrder does not show any differences.
  /// This method only marks first misplaced element.
  /// </summary>
  /// <param name="headElement">The head element of the current comparison context.</param>
  /// <param name="groupElement">The name of the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="validElement">The XML element from the valid file.</param>
  /// <returns>True if the child elements are identical; otherwise, false.</returns>
  private bool CompareChildElementsOrder(XElement headElement, XElement? groupElement, XElement testElement, XElement validElement)
  {
    bool ok = true;
    var validItems = validElement.Elements().ToList();
    var testItems = testElement.Elements().ToList();
    var misplacedItems = new Dictionary<XElement, XElement>();
    int validIndex, testIndex;
    for (validIndex = 0, testIndex = 0; validIndex < validItems.Count() && testIndex < testItems.Count(); validIndex++, testIndex++)
    {
      var validItem = validItems[validIndex];
      var testItem = testItems[testIndex];

      //Console.WriteLine($"Comparing {testItem.Name} with {validItem.Name}");
      if (misplacedItems.TryGetValue(testItem, out var item))
      {
        if (!CompareXmlElements(headElement, groupElement, testItem, item))
          ok = false;

        validIndex--;
      }
      else if (testItem.Name != validItem.Name)
      {

        var foundTestItem = FindFirstEqualElement(testItems, testIndex + 1, validItem);
        var foundValidItem = FindFirstEqualElement(validItems, validIndex + 1, testItem);
        if (foundValidItem == null)
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testItem, $"Excessive element {testItem.GetStartTag()}",
            WhereToAdd.Before);
          validIndex--;
          ok = false;
        }
        else if (foundTestItem != null)
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, foundTestItem, $"Misplaced element {foundTestItem.GetStartTag()}",
            WhereToAdd.Before);
          ok = false;
          misplacedItems.Add(foundTestItem, validItem);
        }
        else
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testItem, $"Missing element {validItem.GetStartTag()}",
            WhereToAdd.Before);
          testIndex--;
          ok = false;
        }
      }
      else
        if (!CompareXmlElements(headElement, groupElement, testItem, validItem))
          ok = false;
    }
    if (testIndex < testItems.Count())
    {
      if (groupElement == null)
        groupElement = testElement;
      for (int i = testIndex; i < testItems.Count(); i++)
        EmitDiffEntry(headElement, groupElement, testItems[i], $"Excessive element {testItems[i].GetStartTag()}",
          WhereToAdd.Before);
      ok = false;
    }
    if (validIndex < validItems.Count())
    {
      ok = false;
      if (groupElement == null)
        groupElement = testElement;
      for (int i = validIndex; i < validItems.Count(); i++)
        EmitDiffEntry(headElement, groupElement, testElement, $"Missing element {validItems[i].GetStartTag()}",
          WhereToAdd.LastItem);

    }
    return ok;
  }

  /// <summary>
  /// Finds, in test items, first item with the name equal to valid item. 
  /// </summary>
  /// <param name="testItems">List of items where to find</param>
  /// <param name="startIndex">Start index to begin the search</param>
  /// <param name="validItem">The valid item to find</param>
  /// <returns>The first matching XElement or null if not found</returns>
  private XElement? FindFirstEqualElement(List<XElement> testItems, int startIndex, XElement validItem)
  {
    for (int k = startIndex; k < testItems.Count(); k++)
    {
      if (testItems[k].Name == validItem.Name)
      {
        return testItems[k];
      }
    }
    return null;
  }

  /// <summary>
  /// Writes a difference entry to the diff file, including the test and valid XML elements, and optional messages for missing or differing items.
  /// </summary>
  /// <param name="headElement">The XML element representing the head to which the elements belong.</param>
  /// <param name="groupElement">The XML element representing the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="testItemMessage">An optional message for the test item.</param>
  /// <param name="whereToAdd">Specifies where to add the comment in the XML element.</param>
  public void EmitDiffEntry(XElement headElement, XElement groupElement, XElement testElement, string testItemMessage, WhereToAdd whereToAdd)
  {
    var lineNumber = groupElement.GetLineNumber();
    var diffEntry = new DiffEntry
    {
      RootElement = TestRoot,
      HeadElement = headElement,
      GroupElement = groupElement,
      TestElement = testElement,
      Message = testItemMessage,
      TestFileLineNumber = lineNumber,
      WhereToAdd = whereToAdd
    };
    diffEntries.Add(diffEntry);
  }

  public void EmitDiffFile(Differences differences, string diffFileName)
  {
    using (var diffWriter = File.CreateText(diffFileName))
    {
      var diffs = differences.OrderBy(diff => diff.TestFileLineNumber).ToList();
      foreach (var diffEntry in diffs)
      {
        diffEntry.AddMessageToTestElement();
      }

      foreach (var headGrouping in diffs.GroupBy(de => de.HeadElement))
      {
        var headElement = headGrouping.Key;
        if (headElement != null)
        {
          diffWriter.WriteLine($"=== {headElement.GetStartTag()} ===");

          var paths = new XElementPathList(headElement, headGrouping.Select(de => de.TestElement));
          while (paths.RemoveCommonHead()) ;
          foreach (var pathGrouping in paths.GroupBy(path => path.First()))
          {
            var groupElement = pathGrouping.Key;
            diffWriter.WriteLine($"Test file line number: {groupElement.GetLineNumber()}");
            groupElement.WriteDiffEntry(TestRoot, diffWriter);
            diffWriter.WriteLine("--------------------------------");
          }
          break;
        }
      }
    }
  }
}


/// <summary>
/// Static extending methods to use along with XmlComparer
/// </summary>
public static class XmlComparerTools
{
  public static int? GetLineNumber(this XElement element)
  {
    if (element is IXmlLineInfo lineInfo && lineInfo.HasLineInfo())
      return lineInfo.LineNumber;

    return null;
  }

  /// <summary>
  /// Adds comment with a message to the diff entry test element based on the specified WhereToAdd value.
  /// </summary>
  /// <param name="diffEntry"></param>
  public static void AddMessageToTestElement(this DiffEntry diffEntry)
  {
    switch (diffEntry.WhereToAdd)
    {
      case WhereToAdd.Before:
        diffEntry.TestElement.AddBeforeSelf(new XComment(diffEntry.Message));
        break;
      case WhereToAdd.FirstItem:
        diffEntry.TestElement.AddFirst(new XComment(diffEntry.Message));
        break;
      case WhereToAdd.LastItem:
        diffEntry.TestElement.Add(new XComment(diffEntry.Message));
        break;
      case WhereToAdd.After:
        diffEntry.TestElement.AddAfterSelf(new XComment(diffEntry.Message));
        break;
    }
  }
  /// <summary>
  /// Writes a difference entry to the diff file.
  /// </summary>
  /// <param name="diffWriter">The TextWriter to which the difference entry will be written.</param>
  /// <param name="diffEntry">The DiffEntry object containing the details of the difference.</param>
  public static void WriteDiffEntry(this DiffEntry diffEntry, TextWriter diffWriter)
  {
    using (var strWriter = new StringWriter())
    using (XmlWriter xmlWriter = XmlWriter.Create(strWriter,
             new XmlWriterSettings
               { Indent = true, OmitXmlDeclaration = true, NamespaceHandling = NamespaceHandling.OmitDuplicates }))
    {
      if (diffEntry.RootElement != null)
        diffEntry.RootElement.CopyNamespaceAttributes(diffEntry.GroupElement);
      diffEntry.GroupElement.Save(xmlWriter);
      xmlWriter.Flush();
      var testString = strWriter.ToString();

      testString = testString.RemoveNamespaceAttributes();

      diffWriter.WriteLine($"{testString}");
    }
  }

  /// <summary>
  /// Writes a group element to the diff file.
  /// </summary>
  /// <param name="groupElement">The group XElement to list.</param>
  /// <param name="rootElement">The root XElement to copy namespaces to group XElement.</param>
  /// <param name="diffWriter">The TextWriter to which the difference entry will be written.</param>
  public static void WriteDiffEntry(this XElement groupElement, XElement? rootElement, TextWriter diffWriter)
  {
    using (var strWriter = new StringWriter())
    using (XmlWriter xmlWriter = XmlWriter.Create(strWriter,
             new XmlWriterSettings
             { Indent = true, OmitXmlDeclaration = true, NamespaceHandling = NamespaceHandling.OmitDuplicates }))
    {
      if (rootElement != null)
        rootElement.CopyNamespaceAttributes(groupElement);
      groupElement.Save(xmlWriter);
      xmlWriter.Flush();
      var testString = strWriter.ToString();

      testString = testString.RemoveNamespaceAttributes();

      diffWriter.WriteLine($"{testString}");
    }
  }

  /// <summary>
  /// Gets the start tag of an XElement as a string, excluding namespace declarations and xml: attributes.
  /// </summary>
  /// <param name="element">The XElement for which to get the start tag.</param>
  /// <returns>The start tag of the XElement as a string.</returns>
  public static string GetStartTag(this XElement element)
  {
    var xml = element.ToString(SaveOptions.DisableFormatting);
    var endIndex = xml.IndexOf('>');
    var str = endIndex >= 0 ? xml.Substring(0, endIndex + 1) : xml;
    string? trailing = null;
    if (str.EndsWith("/>"))
    {
      str = str.Substring(0, str.Length - 2);
      trailing = "/>";
    }
    else if (str.EndsWith(">"))
    {
      str = str.Substring(0, str.Length - 1);
      trailing = ">";
    }

    var ss = str.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    ss = ss.Where(s => !s.StartsWith("xmlns") && !s.StartsWith("xml:")).ToArray();
    return string.Join(" ", ss) + trailing;
  }

  /// <summary>
  /// Remove namespace attributes from the start tag of an XML string.
  /// </summary>
  /// <param name="xml">The XML string from which to remove namespace attributes.</param>
  /// <returns>The modified XML string without namespace attributes.</returns>
  public static string RemoveNamespaceAttributes(this string xml)
  {
    var str = xml;
    var curPos = 0;
    do
    {
      var xmlnsPos = str.IndexOf(" xmlns:", curPos);
      if (xmlnsPos < 0)
        break;

      var endPos = xmlnsPos;
      while (endPos < str.Length - 7 && str.Substring(endPos, 7) == " xmlns:")
      {
        var quotePos = str.IndexOf('"', endPos);
        if (quotePos < 0)
          return str;

        quotePos = str.IndexOf('"', quotePos + 1);
        if (quotePos < 0)
          return str;

        endPos = quotePos + 1;
      }
      str = str.Remove(xmlnsPos, endPos - xmlnsPos);
      curPos = xmlnsPos;
    } while (curPos < str.Length - 1);
    return str;
  }

  /// <summary>
  /// Copies namespace attributes from the source XElement to the target XElement.
  /// </summary>
  /// <param name="source">The source XElement from which to copy namespace attributes.</param>
  /// <param name="target">The target XElement to which namespace attributes will be copied.</param>
  public static void CopyNamespaceAttributes(this XElement source, XElement target)
  {
    foreach (var attrib in source.Attributes())
    {
      if (attrib.IsNamespaceDeclaration)
      {
        target.SetAttributeValue(attrib.Name, attrib.Value);
      }
    }
  }

  /// <summary>
  /// Gets namespace attributes from the source XElement.
  /// </summary>
  /// <param name="source">The source XElement from which to get namespace attributes.</param>
  public static XmlSerializerNamespaces GetNamespaceAttributes(this XElement source)
  {
    var namespaces = new XmlSerializerNamespaces();
    foreach (var attrib in source.Attributes())
    {
      if (attrib.IsNamespaceDeclaration)
      {
        namespaces.Add(attrib.Name.NamespaceName, attrib.Value);
      }
    }
    return namespaces;
  }
}

/// <summary>
/// Helper path class as a list of XElement.
/// </summary>
public class XElementPath : List<XElement>
{
  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name="items"></param>
  public XElementPath(IEnumerable<XElement> items) : base(items) { }
}

public class XElementPathList : List<XElementPath>
{

  /// <summary>
  /// Creates a list of paths leading from common head element to all test elements contained 
  /// </summary>
  /// <param name="headElement">First common head element</param>
  /// <param name="testElements">The test elements to create paths to</param>
  /// <returns>A list of paths from the head element to each test element</returns>
  public XElementPathList(XElement headElement, IEnumerable<XElement> testElements)
  {
    foreach (var testElement in testElements)
    {
      var head2TestPath = Head2TestPath(headElement, testElement);
      if (head2TestPath != null)
        Add(head2TestPath);
    }
  }

  /// <summary>
  /// Creates a path of elements leading from headElement to testElement (inclusively).
  /// </summary>
  /// <param name="headElement">First element to include in path.</param>
  /// <param name="testElement">Last element to include in path.</param>
  /// <returns>List of elements or null if there is no path from headElement to testElement.</returns>
  private static XElementPath? Head2TestPath(XElement headElement, XElement testElement)
  {
    if (headElement == testElement)
      return new XElementPath([headElement]);
    foreach (var child in headElement.Elements())
    {
      if (child == testElement)
        return new XElementPath([headElement, child]);

      var branch = Head2TestPath(child, testElement);
      if (branch != null)
      {
        branch.Insert(0, headElement);
        return branch;
      }
    }
    return null;
  }


  /// <summary>
  /// Removes common head element from all paths.
  /// </summary>
  /// <returns>true if a list was modified and false if no common head is present.</returns>
  public bool RemoveCommonHead()
  {
    var totalCount = this.Count;
    var first = this.First().FirstOrDefault();
    if (this.Count(path => path.FirstOrDefault() == first) == totalCount)
    {
      foreach (var path in this)
      {
        path.RemoveAt(0);
      }
      return true;
    }
    return false;
  }
}

