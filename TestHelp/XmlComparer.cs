#nullable enable
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

using DocumentFormat.OpenXml.Office2016.Drawing.Command;

namespace TestHelp;

/// <summary>
/// Provides functionality to compare two XML files and report differences.
/// </summary>
public class XmlComparer
{

  private enum WhereToAdd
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
      EmitDiffEntry(TestRoot, TestRoot, 
        $"Element {GetStartTag(TestRoot)} should be a {GetStartTag(ValidRoot)}", WhereToAdd.Before);
      ok = false;
    }
    if (ok)
      if (!CompareXmlElements(null, TestRoot, ValidRoot))
        ok = false;

    if (diffFileName != null)
    {
      if (!ok)
        using (diffWriter = File.CreateText(diffFileName))
        {
          diffWriter.WriteLine($"--- {TestFileName} ---");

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
    return ok;
  }

  /// <summary>
  /// Compares two XML elements and their attributes, child elements, and values recursively.
  /// </summary>
  /// <param name="groupElement">The name of the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="validElement">The XML element from the valid file.</param>
  /// <returns>True if the XML elements are identical; otherwise, false.</returns>
  private bool CompareXmlElements(XElement? groupElement, XElement testElement, XElement validElement)
  {
    var ok = CompareStartElements(groupElement, testElement, validElement);
    if (!CompareChildElements(groupElement, testElement, validElement))
      ok = false;
    return ok;
  }

  private bool CompareStartElements(XElement? groupElement, XElement testElement, XElement validElement)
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
            EmitDiffEntry(groupElement, testElement, $"Missing attribute {validAttribute}", WhereToAdd.Before);
            ok = false;
          }
        }
        else if (testAttribute.Value != validAttribute.Value)
        {
          if (!(testAttribute.Value == "false" && validAttribute.Value == "0"
             || testAttribute.Value == "true" && validAttribute.Value == "1"))
          {
            EmitDiffEntry(groupElement, testElement, $"Attribute {testAttribute} should be {validAttribute}", WhereToAdd.Before);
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
          EmitDiffEntry(groupElement, testElement, $"Excessive attribute {testAttribute}", WhereToAdd.Before);
          ok = false;
        }
      }
    }
    return ok;
  }

  private bool CompareChildElements(XElement? groupElement, XElement testElement, XElement validElement)
  {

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
        EmitDiffEntry(groupElement, testElement, $"Missing element {GetStartTag(validItem)}", WhereToAdd.LastItem);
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
          EmitDiffEntry(groupElement, testElement, $"Missing element {GetStartTag(validItem)}", WhereToAdd.LastItem);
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
              EmitDiffEntry(groupElement, testElement, $"Missing element with ID={validID}", WhereToAdd.LastItem);
              ok = false;
            }
            break;
          }
        }

        if (testItem!.NodeType != validItem.NodeType)
        {
          if (groupElement == null)
            groupElement = testElement.Parent ?? testElement;
          EmitDiffEntry(groupElement, testElement, 
            $"Different type: {GetStartTag(testItem)} should be {validItem.NodeType}", WhereToAdd.Before);
          ok = false;
          continue;
        }

        if (!CompareXmlElements(groupElement, testItem, validItem))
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

        EmitDiffEntry(groupElement, firstExtraElement, $"Excessive element {GetStartTag(firstExtraElement)}", WhereToAdd.Before);
        ok = false;
      }
      testElementsGrouping.Remove(validElementGroup.Key);
    }

    if (testElementsGrouping.Any())
    {
      var firstExtraElement = testElementsGrouping.FirstOrDefault().Value.FirstOrDefault();
      if (firstExtraElement != null)
      {
        EmitDiffEntry(testElement, firstExtraElement, $"Excessive element {GetStartTag(firstExtraElement)}", WhereToAdd.Before);
        ok = false;
      }
    }

    if (validElement.Nodes().FirstOrDefault()?.NodeType == XmlNodeType.Text && testElement.Value != validElement.Value)
    {
      EmitDiffEntry(testElement, testElement, $"{testElement} value should be {validElement}", WhereToAdd.Before);
      ok = false;
    }

    return ok;
  }

  /// <summary>
  /// Writes a difference entry to the diff file, including the test and valid XML elements, and optional messages for missing or differing items.
  /// </summary>
  /// <param name="groupElement">The XML element representing the group to which the elements belong.</param>
  /// <param name="testElement">The XML element from the test file.</param>
  /// <param name="testItemMessage">An optional message for the test item.</param>
  /// <param name="whereToAdd">Specifies where to add the comment in the XML element.</param>
  private void EmitDiffEntry(XElement groupElement, XElement testElement, string testItemMessage, WhereToAdd whereToAdd)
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
      if (TestRoot != null)
        CopyNamespaceAttributes(TestRoot, groupElement);
      groupElement.Save(xmlWriter);
      xmlWriter.Flush();
      testString = strWriter.ToString();
    }

    diffEntries[groupElement] = testString;
  }

  private static string GetStartTag(XElement element)
  {
    var xml = element.ToString(SaveOptions.DisableFormatting);
    string str;
    var endIndex = xml.IndexOf('>');
    str = endIndex >= 0 ? xml.Substring(0, endIndex + 1) : xml;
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

    var ss = str.Split(' ',StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    ss = ss.Where(s => !s.StartsWith("xmlns") && !s.StartsWith("xml:")).ToArray();
    return string.Join(" ", ss) + trailing;
  }

  /// <summary>
  /// Copies namespace attributes from the source XElement to the target XElement.
  /// </summary>
  /// <param name="source">The source XElement from which to copy namespace attributes.</param>
  /// <param name="target">The target XElement to which namespace attributes will be copied.</param>
  private void CopyNamespaceAttributes(XElement source, XElement target)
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