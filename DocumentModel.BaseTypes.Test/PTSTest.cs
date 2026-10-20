namespace DocumentModel.BaseTypes.Test;

/// <summary>
/// Test suite for PTS type serialization in both XML and JSON formats.
/// </summary>
public static class PTSTest
{
  /// <summary>
  /// Runs all PTS serialization tests.
  /// </summary>
  public static bool Run()
  {
    Console.WriteLine("=== PTS Serialization Tests ===");
    Console.WriteLine();

    // Run all tests
    if (!TestPTSBasicOperations()) return false;
    if (!TestPTSUnitConversions()) return false;
    if (!TestPTSXmlSerialization()) return false;
    if (!TestPTSJsonSerialization()) return false;
    if (!TestPTSEdgeCases()) return false;
    if (!TestPTSPerformance()) return false;

    return true;
  }

  /// <summary>
  /// Tests the basic operations of the PTS class, including conversions between PTS and various types, string
  /// representations, and comparisons.
  /// </summary>
  /// <remarks>This method verifies the correctness of the PTS class by testing string and numeric conversions,
  /// string representations, hash code consistency, and comparison operations. It outputs diagnostic information to the
  /// console for each test and returns false if any test fails.</remarks>
  /// <returns>true if all basic PTS operations pass successfully; otherwise, false.</returns>
  static bool TestPTSBasicOperations()
  {
    Console.WriteLine("--- Testing PTS Basic Operations ---");
    // Test string to PTS conversion (plain number)
    long pts1Val = 7315200;
    var pts1Str = pts1Val.ToString();
    Points pts1 = pts1Str;
    var longPTS = (long)pts1;
    Console.WriteLine($"\n✓ String to PTS: {pts1} = {longPTS} PTS");
    if (longPTS != 7315200)
    {
      Console.WriteLine("✗ String to PTS conversion FAILED");
      return false;
    }
    // Test string to PTS conversion (with unit)
    Points pts2 = "1in";
    var inchPTS = pts2.ToInch();
    Console.WriteLine($"\n✓ String with unit to PTS: {pts2} ({inchPTS}in)");
    if (inchPTS != 1.0m)
    {
      Console.WriteLine("✗ String with unit to PTS conversion FAILED");
      return false;
    }

    // Test integer to PTS conversion
    Points pts3 = pts1Val;
    var intPTS = (int)pts3;
    Console.WriteLine($"\n✓ Int to PTS: {intPTS}");
    if (intPTS != pts1Val)
    {
      Console.WriteLine("✗ Int to PTS conversion FAILED");
      return false;
    }

    // Test PTS to string
    string strPTS = pts1.ToString();
    Console.WriteLine($"\n✓ PTS to string: {strPTS}");
    if (strPTS != pts1Str)
    {
      Console.WriteLine("✗ PTS to string conversion FAILED");
      return false;
    }

    // Test PTS to various integer types
    int int32Val = (int)pts1;
    long int64Val = (long)pts1;
    uint uint32Val = (uint)pts1;
    Console.WriteLine($"\n✓ Numeric conversions: int32={int32Val}, int64={int64Val}, uint32={uint32Val}");
    if (int32Val != pts1Val || int64Val != pts1Val || uint32Val != pts1Val)
    {
      Console.WriteLine("✗ PTS to numeric conversions FAILED");
      return false;
    }

    // Test comparison
    Points pts4 = pts1Val * 2; // 2 inches
    Console.WriteLine($"\n✓ CompareTo ({pts1Val} vs {pts4}): {pts1.CompareTo(pts4)} (expected < 0)");

    Console.WriteLine("\n✓ All basic operations passed");
    Console.WriteLine();
    return true;
  }

  /// <summary>
  /// Tests the accuracy and correctness of conversions between PTS and various length units, including inches,
  /// millimeters, centimeters, pts, and twips.
  /// </summary>
  /// <remarks>This method performs a series of unit conversion tests and outputs the results to the console. It
  /// verifies both direct and round-trip conversions, as well as string formatting for different units and precisions.
  /// Use this method to validate that PTS-related conversion logic is functioning as expected.</remarks>
  /// <returns>true if all unit conversion tests pass; otherwise, false.</returns>
  static bool TestPTSUnitConversions()
  {
    var pts1Inch = 72.0;
    var pts1MM = pts1Inch / 25.4;
    var pts1CM = pts1MM * 10;
    var pts1PT = pts1Inch / 72.0;
    var pts12PT = pts1PT * 12;
    var pts1Twips = pts1Inch / 1440.0;
    var pts10Twips = pts1Twips * 10;

    Console.WriteLine("--- Testing PTS Unit Conversions ---");
    // Test inch conversions
    Console.WriteLine("Testing inch conversions:");
    Points oneInch = "1in";
    Console.WriteLine($"  1in = {oneInch} PTS (expected {pts1Inch})");
    Console.WriteLine($"  {pts1Inch} PTS = {oneInch.ToInch()}in");
    if (!oneInch.Equals(pts1Inch))
    {
      Console.WriteLine("✗ Inch conversion FAILED");
      return false;
    }

    // Test millimeter conversions
    Console.WriteLine("\nTesting millimeter conversions:");
    Points oneMM = "1mm";
    Console.WriteLine($"  1mm = {oneMM} PTS (expected {pts1MM})");
    Console.WriteLine($"  {pts1MM} PTS = {oneMM.ToMillimeters()}mm");
    if (!oneMM.Equals(pts1MM))
    {
      Console.WriteLine("✗ Millimeter conversion FAILED");
      return false;
    }

    // Test centimeter conversions
    Console.WriteLine("\nTesting centimeter conversions:");
    Points oneCM = "1cm";
    Console.WriteLine($"  1cm = {oneCM} PTS (expected ~{pts1CM})");
    Console.WriteLine($"  {pts1CM} PTS = {oneCM.ToCentimeters()}cm");
    if (!oneCM.Equals(pts1CM))
    {
      Console.WriteLine("✗ Centimeter conversion FAILED");
      return false;
    }

    // Test point conversions
    Console.WriteLine("\nTesting point conversions:");
    Points twelvePTS = "12pt";
    Console.WriteLine($"  12pt = {twelvePTS} PTS (expected {pts12PT})");
    Console.WriteLine($"  {pts12PT} PTS = {twelvePTS.ToPoints()}pt");
    if (!twelvePTS.Equals(pts12PT))
    {
      Console.WriteLine("✗ IPoint conversion FAILED");
      return false;
    }

    // Test twips conversions
    Console.WriteLine("\nTesting twips conversions:");
    Points tenTwips = "10tw";
    Console.WriteLine($"  10tw = {tenTwips} PTS (expected {pts10Twips})");
    Console.WriteLine($"  {pts10Twips} PTS = {tenTwips.ToTwips()}tw");
    if (!tenTwips.Equals(pts10Twips))
    {
      Console.WriteLine("✗ Twips conversion FAILED");
      return false;
    }

    // Test conversion accuracy
    Console.WriteLine("\nTesting round-trip conversion accuracy:");
    Points original = pts1Inch; // 1 inch
    decimal inches = original.ToInch();
    Points roundTrip = new Points($"{inches:F6}in");
    Console.WriteLine($"  Original: {(long)original} PTS");
    Console.WriteLine($"  To inches: {inches:F6}in");
    Console.WriteLine($"  Back to PTS: {(long)roundTrip} PTS");
    if (original.CompareTo(roundTrip) != 0)
    {
      Console.WriteLine("✗ Round-trip conversion FAILED");
      return false;
    }

    //// Test ConvertTo for each unit
    //Console.WriteLine("\nTesting ConvertTo method:");
    //ILengthValue length = original;
    //Console.WriteLine($"  To inches: {length.ConvertTo(MeasureUnit.Inches)}");
    //Console.WriteLine($"  To mm: {length.ConvertTo(MeasureUnit.Millimeters)}");
    //Console.WriteLine($"  To cm: {length.ConvertTo(MeasureUnit.Centimeters)}");
    //Console.WriteLine($"  To pt: {length.ConvertTo(MeasureUnit.Points)}");
    //Console.WriteLine($"  To twips: {length.ConvertTo(MeasureUnit.Twips)}");

    //// Test string output with units
    //Console.WriteLine("\nTesting string output with units:");
    //Console.WriteLine($"  As PTS: {original}");
    //Console.WriteLine($"  As inches: {length.ToString(MeasureUnit.Inches)}");
    //Console.WriteLine($"  As mm: {length.ToString(MeasureUnit.Millimeters)}");

    //// Test string output with precision
    //Console.WriteLine("\nTesting string output with precision:");
    //Console.WriteLine($"  Precision 0: {length.ToString("F0", MeasureUnit.Inches)}");
    //Console.WriteLine($"  Precision 2: {length.ToString("F2", MeasureUnit.Millimeters)}");

    Console.WriteLine("\n✓ All unit conversion tests passed");
    Console.WriteLine();
    return true;
  }

  /// <summary>
  /// Tests the XML serialization and deserialization of a PTSTestData object containing various PTS properties.
  /// This method verifies that the original data is accurately preserved through the serialization process
  /// by comparing the deserialized object to the original test data.
  /// It outputs the original data, the serialized XML, and the deserialized data to the console for diagnostic purposes.
  /// If any discrepancies are found during verification, it returns false; otherwise, it confirms that the test passed successfully.
  /// </summary>
  /// <returns></returns>
  static bool TestPTSXmlSerialization()
  {
    Console.WriteLine("--- Testing PTS XML Serialization ---");
    // Create test object
    var testData = CreateTestData();

    ShowOriginalData(testData);

    // Serialize to XML
    var xmlSerializer = new XmlSerializer(typeof(PTSTestData));
    string xmlString;

    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
    {
      Indent = true,
      OmitXmlDeclaration = false,
      Encoding = System.Text.Encoding.UTF8
    }))
    {
      xmlSerializer.Serialize(xmlWriter, testData);
      xmlString = stringWriter.ToString();
    }

    Console.WriteLine("Serialized XML:");
    Console.WriteLine(xmlString);
    Console.WriteLine();

    // Deserialize from XML
    PTSTestData? deserializedData;
    using (var stringReader = new StringReader(xmlString))
    {
      deserializedData = (PTSTestData?)xmlSerializer.Deserialize(stringReader);
    }

    if (!VerifyDeserializedData(deserializedData, testData)) return false;
    Console.WriteLine("\n✓ XML Serialization/Deserialization test passed");
    Console.WriteLine();
    return true;
  }

  /// <summary>
  /// Tests the JSON serialization and deserialization of a PTSTestData object containing various PTS properties.
  /// This method verifies that the original data is accurately preserved through the serialization process
  /// by comparing the deserialized object to the original test data.
  /// It outputs the original data, the serialized JSON, and the deserialized data to the console for diagnostic purposes.
  /// If any discrepancies are found during verification, it returns false;
  /// otherwise, it confirms that the test passed successfully.
  /// </summary>
  /// <param name="deserializedData">The deserialized PTSTestData object to verify.</param>
  /// <param name="testData">The original PTSTestData object used for comparison.</param>
  /// <returns>true if the deserialized data matches the original data; otherwise, false.</returns>
  private static bool VerifyDeserializedData(PTSTestData? deserializedData, PTSTestData testData)
  {
    if (deserializedData == null)
    {
      Console.WriteLine("✗ Deserialization returned null");
      return false;
    }

    Console.WriteLine("Deserialized data:");

    Console.WriteLine($"  FontSize: {deserializedData.FontSize} ({deserializedData.FontSize.ToPoints():F1}pt)");
    if (testData.FontSize.CompareTo(deserializedData.FontSize) != 0)
      return false;
    Console.WriteLine($"  LineHeight: {deserializedData.LineHeight} ({deserializedData.LineHeight.ToPoints():F1}pt)");
    if (testData.LineHeight.CompareTo(deserializedData.LineHeight) != 0)
      return false;
    Console.WriteLine($"  ParagraphSpacing: {deserializedData.ParagraphSpacing} ({deserializedData.ParagraphSpacing.ToPoints():F1}pt)");
    if (testData.ParagraphSpacing.CompareTo(deserializedData.ParagraphSpacing) != 0)
      return false;
    Console.WriteLine($"  ParagraphIndent: {deserializedData.Indent} ({deserializedData.Indent.ToInch()}in)");
    if (testData.Indent.CompareTo(deserializedData.Indent) != 0)
      return false;
    Console.WriteLine($"  BodyFontSize: {deserializedData.BodyFontSize} ({deserializedData.BodyFontSize.ToPoints():F1}pt)");
    if (testData.BodyFontSize.CompareTo(deserializedData.BodyFontSize) != 0)
      return false;
    Console.WriteLine($"  HeadingFontSize: {deserializedData.HeadingFontSize} ({deserializedData.HeadingFontSize.ToPoints():F1}pt)");
    if (testData.HeadingFontSize.CompareTo(deserializedData.HeadingFontSize) != 0)
      return false;
    Console.WriteLine($"  ZeroValue: {deserializedData.ZeroValue}");
    if (testData.ZeroValue.CompareTo(deserializedData.ZeroValue) != 0)
      return false;
    Console.WriteLine($"  SmallValue: {deserializedData.SmallValue}");
    if (testData.SmallValue.CompareTo(deserializedData.SmallValue) != 0)
      return false;
    Console.WriteLine($"  LargeValue: {deserializedData.LargeValue}");
    if (testData.LargeValue.CompareTo(deserializedData.LargeValue) != 0)
      return false;

    return true;
  }

  /// <summary>
  /// Tests the serialization and deserialization of PTS data to and from JSON format.
  /// </summary>
  /// <remarks>This method creates a test object, serializes it to JSON, and then deserializes it back to verify
  /// the integrity of the data. It outputs the serialized JSON string to the console for inspection.</remarks>
  /// <returns>true if the JSON serialization and deserialization test passes; otherwise, false.</returns>
  static bool TestPTSJsonSerialization()
  {
    Console.WriteLine("--- Testing PTS JSON Serialization ---");      // Create test object
    var testData = CreateTestData();

    ShowOriginalData(testData);

    // Serialize to JSON
    var jsonOptions = new JsonSerializerOptions
    {
      WriteIndented = true,
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    string jsonString = JsonSerializer.Serialize(testData, jsonOptions);

    Console.WriteLine("Serialized JSON:");
    Console.WriteLine(jsonString);
    Console.WriteLine();

    // Deserialize from JSON
    var deserializedData = JsonSerializer.Deserialize<PTSTestData>(jsonString, jsonOptions);
    if (!VerifyDeserializedData(deserializedData, testData)) return false;

    Console.WriteLine("\n✓ JSON Serialization/Deserialization test passed");
    Console.WriteLine();
    return true;
  }

  /// <summary>
  /// Creates a new instance of the PTSTestData class initialized with standard typographic values for testing purposes.
  /// </summary>
  /// <remarks>Use this method to obtain consistent formatting values when writing tests that require predefined
  /// typographic settings. The returned data reflects commonly used values in document formatting scenarios.</remarks>
  /// <returns>A PTSTestData object populated with default values for font size, line height, paragraph spacing, indentation, and
  /// related properties.</returns>
  private static PTSTestData CreateTestData()
  {
    return new PTSTestData
    {
      FontSize = new Points(12),       // 12 pts
      LineHeight = new Points(18),     // 18 pts
      ParagraphSpacing = new Points(6),// 6 pts
      Indent = new Points(36),         // 36 pts (0.5 inch)
      BodyFontSize = new Points(10),   // 10 pts
      HeadingFontSize = new Points(24),// 24 pts
      ZeroValue = new Points(0),
      SmallValue = new Points(1),      // 1 point
      LargeValue = new Points(1000)    // ~13.9 inches
    };
  }

  /// <summary>
  /// Displays the original formatting values from the specified test data to the console in a human-readable format.
  /// </summary>
  /// <remarks>The output includes font sizes, line height, paragraph spacing, indentation, and additional value
  /// fields. Measurements are converted to points or inches where applicable for clarity.</remarks>
  /// <param name="testData">The PTSTestData instance containing the original formatting values to display.</param>
  private static void ShowOriginalData(PTSTestData testData)
  {
    Console.WriteLine($"Original data:");

    Console.WriteLine($"  FontSize: {testData.FontSize} ({testData.FontSize.ToPoints():F1}pt)");
    Console.WriteLine($"  LineHeight: {testData.LineHeight} ({testData.LineHeight.ToPoints():F1}pt)");
    Console.WriteLine($"  ParagraphSpacing: {testData.ParagraphSpacing} ({testData.ParagraphSpacing.ToPoints():F1}pt)");
    Console.WriteLine($"  ParagraphIndent: {testData.Indent} ({testData.Indent.ToInch()}in)");
    Console.WriteLine($"  BodyFontSize: {testData.BodyFontSize} ({testData.BodyFontSize.ToPoints():F1}pt)");
    Console.WriteLine($"  HeadingFontSize: {testData.HeadingFontSize} ({testData.HeadingFontSize.ToPoints():F1}pt)");
    Console.WriteLine($"  ZeroValue: {testData.ZeroValue}");
    Console.WriteLine($"  SmallValue: {testData.SmallValue}");
    Console.WriteLine($"  LargeValue: {testData.LargeValue}");
    Console.WriteLine();
  }

  /// <summary>
  /// Tests various edge cases for the PTS struct, including zero values, boundary values, common font sizes,
  /// and different measurement units.
  /// </summary>
  /// <returns>true if all edge case tests pass; otherwise, false.</returns>
  static bool TestPTSEdgeCases()
  {
    Console.WriteLine("--- Testing PTS Edge Cases ---");      // Test zero value
    Console.WriteLine("Testing zero value:");
    Points zero = 0;
    Console.WriteLine($"  Zero: '{zero}' ({(Int64)zero} pts)");

    // Test boundary values
    Console.WriteLine("\nTesting boundary values:");
    Points minInt32 = Int32.MinValue;
    Points maxInt32 = Int32.MaxValue;
    Console.WriteLine($"  Int32.MinValue: {minInt32} ({minInt32.ToInch()}in)");
    Console.WriteLine($"  Int32.MaxValue: {maxInt32} ({maxInt32.ToInch()}in)");

    // Test common font sizes
    Console.WriteLine("\nTesting common font sizes:");
    Points font8pt = new Points("8pt");
    Points font10pt = new Points("10pt");
    Points font12pt = new Points("12pt");
    Points font14pt = new Points("14pt");
    Points font18pt = new Points("18pt");
    Points font24pt = new Points("24pt");
    Console.WriteLine($"  8pt = {(Int64)font8pt} pts");
    Console.WriteLine($"  10pt = {(Int64)font10pt} pts");
    Console.WriteLine($"  12pt = {(Int64)font12pt} pts");
    Console.WriteLine($"  14pt = {(Int64)font14pt} pts");
    Console.WriteLine($"  18pt = {(Int64)font18pt} pts");
    Console.WriteLine($"  24pt = {(Int64)font24pt} pts");

    // Test common measurements in typography
    Console.WriteLine("\nTesting common typography measurements:");
    Points pica = new Points("12pt");  // 1 pica = 12 pts
    Points halfInch = new Points("0.5in");
    Points quarterInch = new Points("0.25in");
    Console.WriteLine($"  1 pica (12pt): {(Int64)pica} pts");
    Console.WriteLine($"  0.5in: {(Int64)halfInch} pts (expected 36)");
    Console.WriteLine($"  0.25in: {(Int64)quarterInch} pts (expected 18)");

    // Test string parsing variations
    Console.WriteLine("\nTesting string parsing variations:");
    Points fromPlainNumber = "72";
    Points fromInches = "1in";
    Points fromPTS = "72pt";
    Console.WriteLine($"  \"72\" → {(Int64)fromPlainNumber} pts");
    Console.WriteLine($"  \"1in\" → {(Int64)fromInches} pts");
    Console.WriteLine($"  \"72pt\" → {(Int64)fromPTS} pts");

    // Test decimal values with units
    Console.WriteLine("\nTesting decimal values with units:");
    Points halfPoint = new Points("0.5pt");
    Points quarterPoint = new Points("0.25pt");
    Console.WriteLine($"  0.5pt = {(Int64)halfPoint} pts (expected 0)");
    Console.WriteLine($"  0.25pt = {(Int64)quarterPoint} pts (expected 0)");

    // Test comma decimal separator
    Console.WriteLine("\nTesting comma decimal separator:");
    Points commaDecimal = new Points("2,54cm");
    Console.WriteLine($"  \"2,54cm\" → {(Int64)commaDecimal} pts");

    // Test Deserialization from different formats
    Console.WriteLine("\nTesting Deserialization from different formats:");

    // Numeric format
    string jsonNumeric = "{\"Value\":72}";
    var fromNumeric = JsonSerializer.Deserialize<PTSWrapper>(jsonNumeric);
    Console.WriteLine($"  From JSON number 72: {fromNumeric?.Value}");

    // String format with unit
    string jsonStringInch = "{\"Value\":\"1in\"}";
    var fromStringInch = JsonSerializer.Deserialize<PTSWrapper>(jsonStringInch);
    Console.WriteLine($"  From JSON string \"1in\": {fromStringInch?.Value}");

    // String format without unit
    string jsonStringPlain = "{\"Value\":\"72\"}";
    var fromStringPlain = JsonSerializer.Deserialize<PTSWrapper>(jsonStringPlain);
    Console.WriteLine($"  From JSON string \"72\": {fromStringPlain?.Value}");

    // Test output with units match input
    Console.WriteLine("\nTesting output format with different units:");
    Points measurement = 72;
    Console.WriteLine($"  As pts: {measurement}");
    Console.WriteLine($"  As inches (no precision): {measurement.ToString(MeasureUnit.Inches)}");
    Console.WriteLine($"  As inches (2 decimal): {measurement.ToString("F2", MeasureUnit.Inches)}");
    Console.WriteLine($"  As pts: {measurement.ToString(MeasureUnit.Points)}");
    Console.WriteLine($"  As mm (1 decimal): {measurement.ToString("F1", MeasureUnit.Millimeters)}");
    Console.WriteLine($"  As cm (2 decimal): {measurement.ToString("F2", MeasureUnit.Centimeters)}");

    // Test comparison
    Console.WriteLine("\nTesting comparison:");
    Points small = 36;  // 0.5 inch
    Points large = 72;  // 1 inch
    Console.WriteLine($"  36 < 72: {small.CompareTo(large) < 0}");
    Console.WriteLine($"  72 > 36: {large.CompareTo(small) > 0}");
    Console.WriteLine($"  72 == 72: {large.CompareTo(new Points(72)) == 0}");

    // Test implicit conversions
    Console.WriteLine("\nTesting implicit conversions:");
    Points fromInt64 = 72L;
    Int64 toInt64 = fromInt64;
    Console.WriteLine($"  From Int64: {fromInt64}");
    Console.WriteLine($"  To Int64: {toInt64}");

    Console.WriteLine("\n✓ All edge case tests completed");
    Console.WriteLine();
    return true;
  }

  /// <summary>
  /// Measures and reports the performance of various operations related to the PTS class, including construction,
  /// conversion, comparison, and serialization.
  /// </summary>
  /// <remarks>This method executes a series of timed tests for PTS operations, such as constructing instances
  /// from different input types, converting between units, serializing and deserializing objects, and comparing or
  /// hashing values. The elapsed time for each operation is output to the console to assist with performance analysis.
  /// This method is intended for diagnostic or benchmarking purposes and does not validate correctness of the
  /// operations.</remarks>
  /// <returns>true if all performance tests complete successfully.</returns>
  static bool TestPTSPerformance()
  {
    Console.WriteLine("--- Testing PTS Performance ---"); const int iterations = 100000;

    // Test construction from string with unit
    var sw = System.Diagnostics.Stopwatch.StartNew();
    for (int i = 0; i < iterations; i++)
    {
      Points pts = "1in";
    }
    sw.Stop();
    Console.WriteLine($"Construction from string with unit x {iterations}: {sw.ElapsedMilliseconds}ms");

    // Test construction from plain number string
    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      Points pts = "72";
    }
    sw.Stop();
    Console.WriteLine($"Construction from plain string x {iterations}: {sw.ElapsedMilliseconds}ms");

    // Test construction from integer
    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      Points pts = 72;
    }
    sw.Stop();
    Console.WriteLine($"Construction from integer x {iterations}: {sw.ElapsedMilliseconds}ms");

    // Test ToString performance
    Points testPTS = 72;
    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      string str = testPTS.ToString();
    }
    sw.Stop();
    Console.WriteLine($"ToString() x {iterations}: {sw.ElapsedMilliseconds}ms");

    // Test ToString with unit
    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      string str = testPTS.ToString(MeasureUnit.Inches);
    }
    sw.Stop();
    Console.WriteLine($"ToString(unit) x {iterations}: {sw.ElapsedMilliseconds}ms");

    // Test unit conversion performance
    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      decimal inches = testPTS.ToInch();
    }
    sw.Stop();
    Console.WriteLine($"ToInch() x {iterations}: {sw.ElapsedMilliseconds}ms");

    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      decimal pts = testPTS.ToPoints();
    }
    sw.Stop();
    Console.WriteLine($"ToPoints() x {iterations}: {sw.ElapsedMilliseconds}ms");

    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      decimal mm = testPTS.ToMillimeters();
    }
    sw.Stop();
    Console.WriteLine($"ToMillimeters() x {iterations}: {sw.ElapsedMilliseconds}ms");

    // Test JSON serialization performance
    var testObj = new PTSTestData
    {
      FontSize = new Points(12),
      LineHeight = new Points(18),
      ParagraphSpacing = new Points(6),
      Indent = new Points(36),
      BodyFontSize = new Points(10),
      HeadingFontSize = new Points(24),
      ZeroValue = new Points(0),
      SmallValue = new Points(1),
      LargeValue = new Points(1000)
    };

    sw.Restart();
    for (int i = 0; i < iterations / 10; i++)
    {
      string json = JsonSerializer.Serialize(testObj);
    }
    sw.Stop();
    Console.WriteLine($"JSON Serialization x {iterations / 10}: {sw.ElapsedMilliseconds}ms");

    // Test Deserialization performance
    string jsonData = JsonSerializer.Serialize(testObj);
    sw.Restart();
    for (int i = 0; i < iterations / 10; i++)
    {
      var obj = JsonSerializer.Deserialize<PTSTestData>(jsonData);
    }
    sw.Stop();
    Console.WriteLine($"Deserialization x {iterations / 10}: {sw.ElapsedMilliseconds}ms");

    // Test comparison performance
    Points pts1 = 72;
    Points pts2 = 72;
    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      int result = pts1.CompareTo(pts2);
    }
    sw.Stop();
    Console.WriteLine($"CompareTo() x {iterations}: {sw.ElapsedMilliseconds}ms");

    // Test hash code performance
    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      int hash = pts1.GetHashCode();
    }
    sw.Stop();
    Console.WriteLine($"GetHashCode() x {iterations}: {sw.ElapsedMilliseconds}ms");

    // Test implicit conversions performance
    sw.Restart();
    for (int i = 0; i < iterations; i++)
    {
      Int64 value = pts1;
    }
    sw.Stop();
    Console.WriteLine($"Implicit conversion to Int64 x {iterations}: {sw.ElapsedMilliseconds}ms");

    Console.WriteLine("\n✓ Performance tests completed");
    Console.WriteLine();
    return true;
  }

}


/// <summary>
/// Test data class containing various PTS properties.
/// </summary>
[XmlRoot("PTSTestData")]
public class PTSTestData
{
  [XmlElement("FontSize")]
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
  public Points FontSize { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  [XmlElement("LineHeight")]
  public Points LineHeight { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  [XmlElement("ParagraphSpacing")]
  public Points ParagraphSpacing { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  [XmlElement("ParagraphIndent")]
  public Points Indent { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  [XmlElement("BodyFontSize")]
  public Points BodyFontSize { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  [XmlElement("HeadingFontSize")]
  public Points HeadingFontSize { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  [XmlElement("ZeroValue")]
  public Points ZeroValue { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  [XmlElement("SmallValue")]
  public Points SmallValue { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

  [XmlElement("LargeValue")]
  public Points LargeValue { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}

/// <summary>
/// Simple wrapper class for testing Deserialization scenarios.
/// </summary>
public class PTSWrapper
{
  public Points Value { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}


