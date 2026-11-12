using System.Xml.Linq;

namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Regression test for formatting XML that contains a child default namespace
/// different from the root element namespace.
/// </summary>
public class FormatXmlNamespaceRegressionTest : _AbstractTestClass
{
  public override bool Run(WhichTest whichTest, bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");

    var xml = """
              <BuiltInProperties>
                <coreProperties xmlns:dc="http://purl.org/dc/elements/1.1/"
                                xmlns:dcterms="http://purl.org/dc/terms/"
                                xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                                xmlns="http://schemas.openxmlformats.org/package/2006/metadata/core-properties">
                  <dc:title>Sample</dc:title>
                </coreProperties>
              </BuiltInProperties>
              """;

    try
    {
      var formatted = xml.FormatXml(false);
      _ = XDocument.Parse(formatted);
      if (verbose)
        Console.WriteLine(formatted);
    }
    catch (Exception ex)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} FAILED: {ex.Message}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }
}
