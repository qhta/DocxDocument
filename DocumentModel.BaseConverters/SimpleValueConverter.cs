namespace DocumentModel.OpenXml;

/// <summary>
/// Provides utility methods for converting simple values between types, including support for implicit conversion operators.
/// </summary>
public static class SimpleValueConverter
{
  /// <summary>
  /// Aggregates conversion mappings for converting to various types.
  /// </summary>
  private static readonly ConversionToMap ConversionToMap = new();

  /// <summary>
  /// Aggregates conversion mappings for converting from various types.
  /// </summary>
  private static readonly ConversionFromMap ConversionFromMap = new();

  private static readonly BiDiDictionary<Type, Type> specificConverters = new BiDiDictionary<Type, Type>
  {
    { typeof(Boolean), typeof(BooleanConverter) },
    { typeof(Byte), typeof(ByteConverter) },
    { typeof(BytePercent), typeof(BytePercentConverter) },
    { typeof(CentiPoints), typeof(CentiPointsConverter) },
    { typeof(DateTime), typeof(DateTimeConverter) },
    { typeof(Decimal), typeof(DecimalConverter) },
    { typeof(Degrees), typeof(DegreesConverter) },
    { typeof(Double), typeof(DoubleConverter) },
    { typeof(EMU), typeof(EMUConverter) },
    { typeof(Enum), typeof(EnumTypeConverter) },
    { typeof(Guid), typeof(GuidConverter) },
    { typeof(HexBinary), typeof(HexBinaryConverter) },
    { typeof(HexByte), typeof(HexByteConverter) },
    { typeof(HexChar), typeof(HexCharConverter) },
    { typeof(HexColor), typeof(HexColorConverter) },
    { typeof(HexInt), typeof(HexIntConverter) },
    { typeof(HexLong), typeof(HexLongConverter) },
    { typeof(HalfPoints), typeof(HalfPointsConverter) },
    { typeof(Int32), typeof(Int32Converter) },
    { typeof(Int64), typeof(Int64Converter) },
    { typeof(Percentage), typeof(PercentageConverter) },
    { typeof(Points), typeof(PointsConverter) },
    { typeof(SByte), typeof(SByteConverter) },
    { typeof(Single), typeof(SingleConverter) },
    { typeof(String), typeof(StringConverter) },
    { typeof(String), typeof(StringConverter) },
    { typeof(StringList), typeof(StringListConverter) },
    { typeof(TSBoolean), typeof(TSBooleanConverter) },
    { typeof(Twips), typeof(TwipsConverter) },
    { typeof(UInt16), typeof(UInt16Converter) },
    { typeof(UInt32), typeof(UInt32Converter) },
    { typeof(UInt64), typeof(UInt64Converter) },
    { typeof(UriString), typeof(UriStringConverter) },
  };

  /// <summary>
  /// Static constructor to initialize the conversion maps.
  /// </summary>
  static SimpleValueConverter()
  {
    Init();
  }

  private static bool IsInitialized;

  /// <summary>
  /// Initializes the conversion maps by registering specific converters for each supported type. This method should be called once during application startup to ensure that all conversions are properly set up.
  /// </summary>
  /// <exception cref="InvalidOperationException"></exception>
  public static void Init()
  {
    if (IsInitialized)
      return;
    IsInitialized = true;
    try
    {
      foreach (var kvp in specificConverters)
      {
        var converterType = kvp.Value;
        //Debug.WriteLine($"SimpleValueConverter: Initializing converter for {converterType.Name}");
        RegisterConverterType(converterType);
      }
    }
    catch (Exception ex)
    {
      Debug.WriteLine(ex);
      throw;
    }
  }

  /// <summary>
  /// Registers the conversion methods from a specific converter type into the global conversion maps.
  /// It retrieves the static fields named ConversionToMap and ConversionFromMap from the converter type
  /// and appends their contents to the global ConversionToMap and ConversionFromMap, respectively.
  /// If the required fields are not found, an InvalidOperationException is thrown.
  /// </summary>
  /// <param name="converterType"></param>
  /// <exception cref="InvalidOperationException"></exception>
  public static void RegisterConverterType(Type converterType)
  {
    var conversionToMapField = converterType.GetField(nameof(ConversionToMap),
      BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
    var conversionFromMapField = converterType.GetField(nameof(ConversionFromMap),
      BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
    if (conversionToMapField != null && conversionFromMapField != null)
    {
      var conversionToMap = (ConversionToMap)conversionToMapField.GetValue(null)!;
      var conversionFromMap = (ConversionFromMap)conversionFromMapField.GetValue(null)!;
      ConversionToMap.Append(conversionToMap);
      ConversionFromMap.Append(conversionFromMap);
    }
    else
    {
      throw new InvalidOperationException(
        $"Converter type {converterType.FullName} must have static fields named {nameof(ConversionToMap)} and {nameof(ConversionFromMap)}.");
    }
  }



  /// <summary>
  /// Provides a mapping from custom measurement types to their corresponding base numeric types.
  /// </summary>
  /// <remarks>This dictionary is used to determine the underlying numeric type associated with specific
  /// measurement units, such as Twips, EMU, and HalfPoints. It enables conversion or type resolution scenarios where
  /// the base type of measurement unit is required.</remarks>
  private static readonly Dictionary<Type, Type> BaseTypeMappings = new()
  {
    [typeof(Twips)] = typeof(Int32),
    [typeof(EMU)] = typeof(Int64),
    [typeof(HalfPoints)] = typeof(Int32),
  };

  /// <summary>
  /// Checks if a model type can be converted using the simple value conversion mechanism. This includes value types, enums, and types marked with the SimpleTypeAttribute.
  /// Also accepts types that have specific converters defined in the specificConverters dictionary, allowing for custom conversion logic for those types.
  /// </summary>
  /// <param name="type">The type to check</param>
  /// <returns>true if the type can be converted using the simple value conversion mechanism; otherwise, false.</returns>
  public static bool IsSimpleValueType(this Type type)
  {
    return type.IsValueType || type.IsEnum || type.GetCustomAttribute<SimpleTypeAttribute>() != null ||
           specificConverters.ContainsKey(type);
  }

  /// <summary>
  /// Converts a value to the specified target type using standard type conversion.
  /// </summary>
  /// <param name="value">The value to convert.</param>
  /// <param name="targetType">The type to convert the value to.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string suppressed in the target element</param>
  /// <returns>The converted value, or null if the input is null.</returns>
  /// <exception cref="InvalidOperationException">Thrown if the conversion cannot be performed.</exception>
  public static object? ConvertTo(object? value, Type targetType, string? openXmlDefaultValue = null)
  {
    if (value == null)
      return null;

    var sourceType = value.GetType();
    if (sourceType == targetType)
      return value;

    if (BaseTypeMappings.TryGetValue(sourceType, out var newTargetType))
    {
      if (ConverterBase.TryImplicitConvertTo(value, newTargetType, out var newValue))
      {
        value = newValue;
        targetType = newTargetType;
      }
    }
    return ConverterBase.ConvertTo(value, targetType, ConversionToMap, openXmlDefaultValue);
  }

  /// <summary>
  /// Attempts to convert the specified value to the given target type and returns a value that indicates whether the
  /// conversion succeeded.
  /// </summary>
  /// <remarks>If the value is already of the target type, no conversion is performed and the method returns
  /// true. If the conversion fails, the result parameter will contain the original value.</remarks>
  /// <param name="value">The value to convert. May be null.</param>
  /// <param name="targetType">The type to which to attempt to convert the value. Cannot be null.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string suppressed in the target element</param>
  /// <param name="result">When this method returns, contains the converted value if the conversion succeeded, or the original value if the
  /// conversion failed.</param>
  /// <returns>true if the value was successfully converted to the target type; otherwise, false.</returns>
  public static bool TryConvertTo(object? value, Type targetType, string? openXmlDefaultValue,  out object? result)
  {
    result = value;
    if (value == null)
      return true;

    var sourceType = value.GetType();
    if (sourceType == targetType)
      return true;
    if (ConverterBase.TryConvertTo(value, targetType, ConversionToMap, openXmlDefaultValue, out result))
      return true;

    if (BaseTypeMappings.TryGetValue(sourceType, out var newTargetType))
    {
      if (ConverterBase.TryImplicitConvertTo(value, newTargetType, out var newValue))
      {
        value = newValue;
        targetType = newTargetType;
        if (ConverterBase.TryConvertTo(value, targetType, ConversionToMap, openXmlDefaultValue, out result))
          return true;
      }
    }
    return false;
  }

  /// <summary>
  /// Converts a value to the specified target type using standard type conversion.
  /// </summary>
  /// <param name="value">The value to convert.</param>
  /// <param name="targetType">The type to convert the value to.</param>
  /// <param name="openXmlDefaultValue"></param>
  /// <returns>The converted value, or null if the input is null.</returns>
  /// <exception cref="InvalidOperationException">Thrown if the conversion cannot be performed.</exception>
  public static object? ConvertFrom(object? value, Type targetType, string? openXmlDefaultValue = null)
  {
    if (value == null)
      return null;

    var sourceType = value.GetType();
    if (sourceType == targetType)
      return value;

    if (BaseTypeMappings.TryGetValue(targetType, out var newSourceType))
    {
      if (ConverterBase.TryImplicitConvertFrom(value, targetType, openXmlDefaultValue, out var newValue))
      {
        return newValue;
      }
    }
    return ConverterBase.ConvertFrom(value, targetType, ConversionFromMap, openXmlDefaultValue);
  }

  /// <summary>
  /// Attempts to convert the specified value to the given target type, returning a value that indicates whether the
  /// conversion was successful.
  /// </summary>
  /// <remarks>If the value is null or already of the target type, the method returns true and sets result
  /// accordingly. Otherwise, the method attempts to perform an implicit or mapped conversion. This method does not
  /// throw exceptions for failed conversions.</remarks>
  /// <param name="value">The value to convert. May be null.</param>
  /// <param name="targetType">The type to which to attempt to convert the value. Cannot be null.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string used when no value is provided</param>
  /// <param name="result">When this method returns, contains the converted value if the conversion succeeded, or the original value if it
  /// was null or already of the target type; otherwise, contains null. This parameter is passed uninitialized.</param>
  /// <returns>true if the conversion was successful or the value was null; otherwise, false.</returns>
  public static bool TryConvertFrom(object? value, Type targetType, string? openXmlDefaultValue, out object? result)
  {
    if (value == null)
    {
      result = null;
      return true;
    }

    var sourceType = value.GetType();
    if (sourceType == targetType)
    {
      result = value;
      return true;
    }
    if (ConverterBase.TryImplicitConvertFrom(value, targetType, openXmlDefaultValue, out var newValue))
    {
      result = newValue;
      return true;
    }
    return ConverterBase.TryConvertFrom(value, targetType, ConversionFromMap, openXmlDefaultValue, out result);
  }

  /// <summary>
  /// Generic method to attempt conversion from an OpenXmlElementTypes to a ModelElementType. It first checks for null values, then attempts implicit conversion if a base type mapping exists, and finally uses the conversion map to perform the conversion.
  /// </summary>
  /// <typeparam name="ModelElementType">The type of the model element to which to convert.</typeparam>
  /// <typeparam name="OpenXmlElementType">The type of the OpenXml element to convert from.</typeparam>
  /// <param name="value">The value to convert. May be null.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string used when no value is provided</param>
  /// <param name="result">When this method returns, contains the converted value if the conversion succeeded, or the original value if it
  /// was null or already of the target type; otherwise, contains null. This parameter is passed uninitialized.</param>
  /// <returns>true if the conversion was successful or the value was null; otherwise, false.</returns>
  public static bool TryConvertFrom<ModelElementType, OpenXmlElementType>(OpenXmlElementType? value, string? openXmlDefaultValue, out ModelElementType? result)
  {
    if (value == null)
    {
      result = default;
      return true;
    }

    var targetType = typeof(ModelElementType);
    targetType = targetType.GetNotNullableType();

    if (BaseTypeMappings.TryGetValue(targetType, out var newSourceType))
    {
      if (ConverterBase.TryImplicitConvertFrom(value, targetType, openXmlDefaultValue, out var newValue))
      {
        result = (ModelElementType?)newValue;
        return true;
      }
    }

    if (ConverterBase.TryConvertFrom(value, targetType, ConversionFromMap, openXmlDefaultValue, out var anyResult))
    {
      result = (ModelElementType?)anyResult;
      return true;
    }
    result = default;
    return false;
  }
}
