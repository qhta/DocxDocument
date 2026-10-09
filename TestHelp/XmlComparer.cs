#nullable enable
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;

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
  public bool IgnoreElementsOrder { get; set; }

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

    var testXml = XDocument.Load(testFileName);
    var validXml = XDocument.Load(validFileName);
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
      if (!CompareXmlElements(null, null, TestRoot, ValidRoot))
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
  private bool CompareXmlElements(XElement? headElement, XElement? groupElement, XElement testElement, XElement validElement)
  {
    if (headElement == null)
      if (testElement.Name.LocalName == "p")
        headElement = testElement;
    // ReSharper disable once ReplaceWithSingleAssignment.True
    var ok = true;
    if (!CompareAttributes(headElement, groupElement, testElement, validElement))
      ok = false;
    if (IgnoreElementsOrder)
    {
      if (!CompareChildElementsIgnoringOrder(headElement, groupElement, testElement, validElement))
        ok = false;
    }
    else
    {
      if (!CompareChildElements(headElement, groupElement, testElement, validElement))
        ok = false;
    }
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
  private bool CompareAttributes(XElement? headElement, XElement? groupElement, XElement testElement, XElement validElement)
  {
    bool ok = true;
    if (groupElement == null)
      groupElement = testElement.Parent ?? testElement;
    foreach (var validAttribute in validElement.Attributes())
    {
      var testAttribute = testElement.Attribute(validAttribute.Name);
      if (testAttribute == null)
      {
        if (testElement == TestRoot || !validAttribute.IsNamespaceDeclaration)
        {
          if (validAttribute.Value != "")
          {
            EmitDiffEntry(headElement, groupElement, testElement, $"Missing attribute {validAttribute}",
              WhereToAdd.FirstItem);
            ok = false;
          }
        }
      }
      else if (testAttribute.Value.Replace("\x0A", "") != validAttribute.Value.Replace("\x0A", ""))
      {
        if (!(testAttribute.Value == "false" && (validAttribute.Value == "0" || validAttribute.Value == "f" || validAttribute.Value == "")
           || (testAttribute.Value == "true" && (validAttribute.Value == "1" || validAttribute.Value == "t" || validAttribute.Value == "on"))))
        {
          EmitDiffEntry(headElement, groupElement, testElement, $"Attribute {testAttribute} should be {validAttribute}", WhereToAdd.FirstItem);
          ok = false;
        }
      }
    }

    foreach (var testAttribute in testElement.Attributes())
    {
      var validAttribute = validElement.Attribute(testAttribute.Name);
      if (validAttribute == null)
      {
        // ignore xml:space="preserve"
        if (!(testAttribute.Name == XNamespace.Xml + "space" && testAttribute.Value == "preserve"
              || testAttribute.Value == "1" || testAttribute.Value == "on"))
        {
          EmitDiffEntry(headElement, groupElement, testElement, $"Excessive attribute {testAttribute}", WhereToAdd.FirstItem);
          ok = false;
        }
      }
    }
    return ok;
  }

  /// <summary>
  /// Compares child elements of two XML elements. Reports differences, including missing or excessive elements.
  /// </summary>
  /// <param name="headElement">The head element of the current comparison context.</param>
  /// <param name="groupElement">The name of the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="validElement">The XML element from the valid file.</param>
  /// <returns>True if the child elements are identical; otherwise, false.</returns>
  private bool CompareChildElements(XElement? headElement, XElement? groupElement, XElement testElement, XElement validElement)
  {
    if (groupElement == null)
    {
      if (!_verbose)
      {
        if (elementsChecked % 1000 == 0)
          Console.Write(".");
        elementsChecked++;
      }
    }
    bool ok = true;

    var validItems = validElement.Elements().ToArray();
    var testItems
      = testElement.Elements().ToArray();
    for (int i = 0, j = 0; i < validItems.Count() && j < testItems.Count(); i++, j++)
    {
      var validItem = validItems[i];
      var testItem = testItems[j];

      if (testItem!.Name != validItem.Name)
      {
        if (j < testItems.Count() - 1 && testItems[j + 1].Name == validItem.Name)
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testItem, $"Excessive element {testItem.GetStartTag()}",
              WhereToAdd.Before);
          ok = false;
          i--;  // test the same validItem with the next testItem
        }
        else
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testItem, $"Missing element {validItem.GetStartTag()}",
            WhereToAdd.Before);
          ok = false;
          j--;  // test the same testItem with the next validItem
        }
      }
      else
        if (!CompareXmlElements(headElement, groupElement, testItem, validItem))
        {
          ok = false;
          continue;
        }
    }

    if (validItems.Count() > testItems.Count())
    {
      var firstMissingItem = validItems[testItems.Count()];
      if (groupElement == null)
        groupElement = testElement.Parent ?? testElement;
      EmitDiffEntry(headElement, groupElement, testElement, $"Missing element {firstMissingItem.GetStartTag()}", WhereToAdd.LastItem);
      ok = false;
    }
    else
      if (testItems.Count() > validItems.Count())
      {
        var firstExtraItem = testItems[validItems.Count()];
        if (groupElement == null)
          groupElement = testElement.Parent ?? testElement;
        EmitDiffEntry(headElement, groupElement, firstExtraItem, $"Excessive element {firstExtraItem.GetStartTag()}", WhereToAdd.Before);
        ok = false;
      }

    return ok;

  }

  /// <summary>
  /// Compares child elements of two XML elements ignoring their order. Reports differences, including missing or excessive elements.
  /// </summary>
  /// <param name="headElement">The head element of the current comparison context.</param>
  /// <param name="groupElement">The name of the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="validElement">The XML element from the valid file.</param>
  /// <returns>True if the child elements are identical; otherwise, false.</returns>
  private bool CompareChildElementsIgnoringOrder(XElement? headElement, XElement? groupElement, XElement testElement, XElement validElement)
  {
    if (groupElement == null)
    {
      if (!_verbose)
      {
        if (elementsChecked % 1000 == 0)
          Console.Write(".");
        elementsChecked++;
      }
    }
    bool ok = true;
    var validElementsGrouping = validElement.Elements().GroupBy(item => item.Name).ToDictionary(item => item.Key);
    var testElementsGrouping = testElement.Elements().GroupBy(item => item.Name).ToDictionary(item => item.Key);

    foreach (var validElementGroup in validElementsGrouping)
    {
      var validItem = validElementGroup.Value.First();

      if (!testElementsGrouping.TryGetValue(validElementGroup.Key, out var testElementsGroup))
      {
        if (!(validItem.IsEmpty && validItem.Name.LocalName.StartsWith("title")))
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testElement, $"Missing element {validItem.GetStartTag()}",
            WhereToAdd.LastItem);
          ok = false;
        }
        continue;
      }

      var validElements = validElementGroup.Value.ToArray();
      var testElements = testElementsGroup!.ToArray();
      for (int i = 0; i < validElements.Count(); i++)
      {
        validItem = validElements[i];
        if (i >= testElements.Count())
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testElement, $"Missing element {validItem.GetStartTag()}", WhereToAdd.LastItem);
          ok = false;
          continue;
        }
        var testItem = testElements[i];

        foreach (var idAttrib in IdAttributes)
        {
          string? validID = validItem.Attribute(idAttrib)?.Value;
          if (validID != null)
          {
            testItem = testElement.XPathSelectElement($"{validItem}[@{idAttrib}='{validID}']");
            if (testItem == null)
            {
              if (groupElement == null)
                groupElement = testElement.Parent ?? testElement;
              EmitDiffEntry(headElement, groupElement, testElement, $"Missing element with ID={validID}", WhereToAdd.LastItem);
              ok = false;
            }
            break;
          }
        }

        if (testItem!.NodeType != validItem.NodeType)
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(headElement, groupElement, testElement,
            $"Different tag type: {testItem.GetStartTag()} should be {validItem.NodeType}", WhereToAdd.Before);
          ok = false;
          continue;
        }

        if (!CompareXmlElements(headElement, groupElement, testItem, validItem))
        {
          ok = false;
          continue;
        }
      }
      if (testElements.Count() > validElements.Count())
      {
        if (groupElement == null)
          groupElement = testElement.Parent ?? testElement;
        var firstExtraElement = testElements[validElements.Count()];

        EmitDiffEntry(headElement, groupElement, firstExtraElement, $"Excessive element {firstExtraElement.GetStartTag()}", WhereToAdd.Before);
        ok = false;
      }
      testElementsGrouping.Remove(validElementGroup.Key);
    }

    if (testElementsGrouping.Any())
    {
      var firstExtraElement = testElementsGrouping.FirstOrDefault().Value.FirstOrDefault();
      if (firstExtraElement != null)
      {
        EmitDiffEntry(headElement, testElement, firstExtraElement, $"Excessive element {firstExtraElement.GetStartTag()}", WhereToAdd.Before);
        ok = false;
      }
    }

    if (validElement.Nodes().FirstOrDefault()?.NodeType == XmlNodeType.Text && testElement.Value != validElement.Value)
    {
      EmitDiffEntry(headElement, testElement, testElement, $"{testElement.GetStartTag()} value should be {validElement.GetStartTag()}   ", WhereToAdd.Before);
      ok = false;
    }

    return ok;
  }

  /// <summary>
  /// Writes a difference entry to the diff file, including the test and valid XML elements, and optional messages for missing or differing items.
  /// </summary>
  /// <param name="headElement">The XML element representing the head to which the elements belong.</param>
  /// <param name="groupElement">The XML element representing the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="testItemMessage">An optional message for the test item.</param>
  /// <param name="whereToAdd">Specifies where to add the comment in the XML element.</param>
  public void EmitDiffEntry(XElement? headElement, XElement groupElement, XElement testElement, string testItemMessage, WhereToAdd whereToAdd)
  {
    if (_verbose)
      Console.WriteLine(testItemMessage);
    var diffEntry = new DiffEntry
    {
      RootElement = TestRoot,
      HeadElement = headElement,
      GroupElement = groupElement,
      TestElement = testElement,
      Message = testItemMessage,
      WhereToAdd = whereToAdd
    };
    diffEntries.Add(diffEntry);
  }
}


/// <summary>
/// Static extending methods to use along with XmlComparer
/// </summary>
public static class XmlComparerTools
{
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


      if (diffEntry.HeadElement != null)
        diffWriter.WriteLine($"---- {diffEntry.HeadElement.GetStartTag()} ----");
      diffWriter.WriteLine($"{testString}");
      diffWriter.WriteLine($"=======================");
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
