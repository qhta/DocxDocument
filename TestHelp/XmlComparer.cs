#nullable enable
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;

namespace TestHelp;

/// <summary>
/// Provides functionality to compare two XML files and report differences.
/// </summary>
public class XmlComparer
{

  public enum WhereToAdd
  {
    Before,
    FirstItem,
    LastItem,
    After
  }
  /// <summary>
  /// Gets the name of the test XML file being compared.
  /// </summary>
  public string TestFileName { get; private set; } = null!;
  /// <summary>
  /// Gets the name of the valid XML file being compared.
  /// </summary>  
  public string ValidFileName { get; private set; } = null!;

  private StreamWriter diffWriter { get; set; } = null!;
  private XElement? TestRoot;
  private XElement? ValidRoot;

  private readonly string[] IdAttributes = ["ID", "key"];

  private readonly Dictionary<XElement, string> diffEntries = new();

  private bool _verbose;

  private int elementsChecked = 0;

  /// <summary>
  /// Compares two XML files and reports differences.
  /// </summary>
  /// <param name="testFileName">The path to the test XML file.</param>
  /// <param name="validFileName">The path to the valid XML file.</param>
  /// <param name="diffFileName">The path to the diff XML file.</param>
  /// <param name="verbose">If true, enables verbose output to console.</param>
  /// <returns>True if the XML files are identical; otherwise, false.</returns>
  public bool CompareXmlFiles(string testFileName, string validFileName, string? diffFileName = null, bool verbose=false)
  {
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
      EmitDiffEntry(TestRoot,TestRoot, TestRoot, 
        $"Element {TestRoot.GetStartTag()} should be a {ValidRoot.GetStartTag()}", WhereToAdd.Before);
      ok = false;
    }
    if (ok)
      if (!CompareXmlElements(TestRoot, null, TestRoot,ValidRoot))
        ok = false;

    if (diffFileName != null)
    {
      if (!ok)
        using (diffWriter = File.CreateText(diffFileName))
        {
          foreach (var diffEntry in diffEntries)
          {
            WriteDiffEntry(diffEntry.Key, diffEntry.Value);
          }
        }
      else
      {
        if (File.Exists(diffFileName))
          File.Delete(diffFileName);
      }
    }
    if (!_verbose)
      Console.WriteLine();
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
    var ok = CompareAttributes(headElement, groupElement, testElement, validElement);
    if (!CompareChildElements(headElement, groupElement, testElement, validElement))
      ok = false;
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
            EmitDiffEntry(headElement, groupElement, testElement, $"Missing attribute {validAttribute}", WhereToAdd.Before);
            ok = false;
          }
        }
        else if (testAttribute.Value != validAttribute.Value)
        {
          if (!(testAttribute.Value == "false" && validAttribute.Value == "0"
             || testAttribute.Value == "true" && validAttribute.Value == "1"))
          {
            EmitDiffEntry(headElement, groupElement, testElement, $"Attribute {testAttribute} should be {validAttribute}", WhereToAdd.Before);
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
        if (!(testAttribute.Name == XNamespace.Xml + "space" && testAttribute.Value == "preserve"))
        {
          EmitDiffEntry(headElement, groupElement, testElement, $"Excessive attribute {testAttribute}", WhereToAdd.Before);
          ok = false;
        }
      }
    }
    return ok;
  }

  /// <summary>
  /// Compares child elements of two XML elements and reports differences, including missing or excessive elements.
  /// </summary>
  /// <param name="headElement">The head element of the current comparison context.</param>
  /// <param name="groupElement">The name of the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="validElement">The XML element from the valid file.</param>
  /// <returns>True if the child elements are identical; otherwise, false.</returns>
  private bool CompareChildElements(XElement? headElement, XElement? groupElement, XElement testElement, XElement validElement)
  {
    if (groupElement==null)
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
        if (groupElement == null)
          groupElement = testElement.Parent ?? testElement;
        EmitDiffEntry(headElement, groupElement, testElement, $"Missing element {validItem.GetStartTag()}", WhereToAdd.LastItem);
        ok = false;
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
            $"Different type: {testItem.GetStartTag()} should be {validItem.NodeType}", WhereToAdd.Before);
          ok = false;
          continue;
        }

        if (!CompareXmlElements(headElement, groupElement, testItem, validItem))
        {
          ok = false;
          continue;
        }
      }
      if (testElements.Count()>validElements.Count())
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
    string testString;

    switch (whereToAdd)
    {
      case WhereToAdd.Before:
        testElement.AddBeforeSelf(new XComment(testItemMessage));
        break;
      case WhereToAdd.FirstItem:
        testElement.AddFirst(new XComment(testItemMessage));
        break;
      case WhereToAdd.LastItem:
        testElement.Add(new XComment(testItemMessage));
        break;
      case WhereToAdd.After:
        testElement.AddAfterSelf(new XComment(testItemMessage));
        break;
    }
    if (_verbose)
      Console.WriteLine(testItemMessage);
    using (var strWriter = new StringWriter())
    using (XmlWriter xmlWriter =
           XmlWriter.Create(strWriter, new XmlWriterSettings { Indent = true, OmitXmlDeclaration = true, NamespaceHandling = NamespaceHandling.OmitDuplicates }))
    {
      if (headElement != null)
        headElement.CopyNamespaceAttributes(groupElement);
      groupElement.Save(xmlWriter);
      xmlWriter.Flush();
      testString = strWriter.ToString();
      //testString = testString.RemoveNamespaceAttributes();
    }

    if (headElement != null)
      testString = $"<!-- {headElement.GetStartTag()} -->\r\n{testString}";
    diffEntries[groupElement] = testString;
  }


  /// <summary>
  /// Writes a difference entry to the diff file, including the test string and a separator.
  /// </summary>
  /// <param name="groupElement"></param>
  /// <param name="testString"></param>
  private void WriteDiffEntry(XElement groupElement, string testString)
  {
    diffWriter.WriteLine($"{testString}");
    diffWriter.WriteLine($"=======================");
  }

}

public static class XmlComparerTools
{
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
