// ReSharper disable SpecifyACultureInStringConversionExplicitly

using System.Linq.Expressions;

namespace DocumentModel.BaseTypes.Test;
using DocumentFormat.OpenXml;
using DXDD = DocumentFormat.OpenXml.Drawing.Diagrams;
using DXEMMA =DocumentFormat.OpenXml.EMMA;
/// <summary>
/// Test suite for HexPercent type serialization in both XML and JSON formats.
/// </summary>
public static class BaseOpenXmlTypesTest
{
  /// <summary>
  /// Runs all HexPercent serialization tests.
  /// </summary>
  public static bool Run()
  {
    Console.WriteLine("=== BaseOpenXmlTypesTest Tests ===");
    Console.WriteLine();

    // Run all tests
    if (!TestOpenXmlEnumValues()) return false;
    if (!TestOpenXmlListValues()) return false;

    return true;
  }

  private static readonly Type[] OpenXmlListValueTypes =
  [
    typeof(ListValue<StringValue>),
    typeof(ListValue<BooleanValue>),
    typeof(ListValue<Int32Value>),
    typeof(ListValue<UInt32Value>),
    typeof(ListValue<DecimalValue>),
    typeof(ListValue<EnumValue<DXDD.AxisValues>>),
    typeof(ListValue<EnumValue<DXDD.ElementValues>>),
    typeof(ListValue<EnumValue<DXEMMA.MediumValues>>)
  ];

  private static readonly ListValueWrapper OpenXmlListValue =
  new ListValueWrapper
  {
    StringListValue = new ListValue<StringValue>( ["abc", "def" ,"ghi"] ),
    BooleanListValue = new ListValue<BooleanValue>([true, false, true]),
    Int32ListValue = new ListValue<Int32Value>([1, 0, -1]),
    UInt32ListValue = new ListValue<UInt32Value>( [0, 1, 2] ),
    DecimalListValue = new ListValue<DecimalValue>([1.1m, 2.2m, 3.3m] ),
    AxisListValue = new ListValue<EnumValue<DXDD.AxisValues>>([DXDD.AxisValues.Ancestor, DXDD.AxisValues.AncestorOrSelf, DXDD.AxisValues.Child]),
    ElementListValue = new ListValue<EnumValue<DXDD.ElementValues>>([DXDD.ElementValues.All, DXDD.ElementValues.Document, DXDD.ElementValues.Presentation]),
    MediumListValue = new ListValue<EnumValue<DXEMMA.MediumValues>>([DXEMMA.MediumValues.Acoustic, DXEMMA.MediumValues.Tactile])
  };

  private static bool TestOpenXmlEnumValues()
  {
    Console.WriteLine("--- Testing OpenXml EnumValues ---"); 
    Console.WriteLine("");
    var ok = true;

    DXDD.ElementValues elementValue = DXDD.ElementValues.Document;
    var str1 = elementValue.ToString();
    Console.WriteLine($"    OpenXml enum value ToString = {str1}");
    var newValue1 = new DXDD.ElementValues("doc");
    if (!newValue1.Equals(elementValue))
    {
      Console.WriteLine($"    ERROR: newValue1 does not equal elementValue");
      //ok = false;
    }

    var str2 = (elementValue as IEnumValue).Value;
    Console.WriteLine($"    OpenXml enum value Value = {str2}");
    var newValue2 = new DXDD.ElementValues(str2);
    if (!newValue2.Equals(elementValue))
    {
      Console.WriteLine($"    ERROR: newValue2 does not equal elementValue");
      ok = false;

    }
    Console.WriteLine();
    Console.WriteLine();

    return ok;
  }

  private static bool TestOpenXmlListValues()
  {
    Console.WriteLine("--- Testing OpenXml ListValues ---");
    Console.WriteLine("");
    var ok = true;

    var xmlLines = new List<string>
    {
      "<ListValueWrapper>"
    };

    var properties = typeof(ListValueWrapper).GetProperties();
    foreach (var property in properties)
    {
      var typeOk = OpenXmlListValueTypes.Contains(property.PropertyType);
      ok &= typeOk;

      var value = property.GetValue(OpenXmlListValue) as OpenXmlSimpleType;
      var innerText = value?.InnerText ?? string.Empty;

      Console.WriteLine($"{TestHelper.OkMarker(typeOk)} {property.Name} ({property.PropertyType.Name})");
      Console.WriteLine($"    OpenXml text: {innerText}");

      xmlLines.Add($"  <{property.Name}>{innerText}</{property.Name}>");
    }

    xmlLines.Add("</ListValueWrapper>");

    Console.WriteLine();
    Console.WriteLine("OpenXml format:");
    Console.WriteLine(string.Join(Environment.NewLine, xmlLines));
    Console.WriteLine();

    return ok;
  }
}


/// <summary>
/// Simple wrapper class for testing Serialization scenarios.
/// </summary>
public class ListValueWrapper
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
  public ListValue<StringValue> StringListValue { get; set; } = null!;
  public ListValue<BooleanValue> BooleanListValue { get; set; } = null!;
  public ListValue<Int32Value> Int32ListValue { get; set; } = null!;
  public ListValue<UInt32Value> UInt32ListValue { get; set; } = null!;
  public ListValue<DecimalValue> DecimalListValue { get; set; } = null!;
  public ListValue<EnumValue<DocumentFormat.OpenXml.Drawing.Diagrams.AxisValues>> AxisListValue { get; set; } = null!;
  public ListValue<EnumValue<DocumentFormat.OpenXml.Drawing.Diagrams.ElementValues>> ElementListValue { get; set; } = null!;
  public ListValue<EnumValue<DocumentFormat.OpenXml.EMMA.MediumValues>> MediumListValue { get; set; } = null!;

}


