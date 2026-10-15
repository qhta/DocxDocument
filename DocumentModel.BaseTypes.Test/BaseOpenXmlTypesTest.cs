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

  private static bool TestOpenXmlListValues()
  {
    Console.WriteLine("--- Testing OpenXml ListValues ---"); 
    Console.WriteLine("");
    var ok = true;
    foreach (var type in OpenXmlListValueTypes)
    {
      var testData = Activator.CreateInstance(type);
      var itemType = type.GetGenericArguments()[0];
      var itemBaseType = itemType.BaseType;
    }
    return ok;
  }
}


/// <summary>
/// Simple wrapper class for testing Serialization scenarios.
/// </summary>
public class ListValueWrapper
{
  public ListValue<StringValue> StringListValue { get; set; }
  public ListValue<BooleanValue> BooleanListValue { get; set; }
  public ListValue<Int32Value> Int32ListValue { get; set; }
  public ListValue<UInt32Value> UInt32ListValue { get; set; }
  public ListValue<DecimalValue> DecimalListValue { get; set; }
  public ListValue<EnumValue<DocumentFormat.OpenXml.Drawing.Diagrams.AxisValues>> AxisListValue { get; set; }
  public ListValue<EnumValue<DocumentFormat.OpenXml.Drawing.Diagrams.ElementValues>> ElementListValue { get; set; }
  public ListValue<EnumValue<DocumentFormat.OpenXml.EMMA.MediumValues>> MediumListValue { get; set; }

}


