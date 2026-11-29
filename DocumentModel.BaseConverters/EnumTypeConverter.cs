namespace DocumentModel.OpenXml;

/// <summary>
/// Provides conversion methods for Enum value to/from Open XML.
/// </summary>
public static partial class EnumTypeConverter
{
  private static readonly ConversionMethodInfo[] supportedConversions =
  [
    new(typeof(Enum), typeof(ValueType), nameof(ConvertFromValueType), nameof(ConvertToValueType)),
    new(typeof(Enum), typeof(DX.EnumValue<>), nameof(ConvertFromEnumValue), nameof(ConvertToEnumValue)),
    new(typeof(Enum), typeof(DX.IEnumValue), nameof(ConvertFromIEnumValue), nameof(ConvertToIEnumValue)),
    new(typeof(Enum), typeof(DX.SByteValue), nameof(ConvertFromSByteValue), nameof(ConvertToSByteValue)),
    new(typeof(Enum), typeof(DX.Int16Value), nameof(ConvertFromInt16Value), nameof(ConvertToInt16Value)),
    new(typeof(Enum), typeof(DX.Int32Value), nameof(ConvertFromInt32Value), nameof(ConvertToInt32Value)),
    new(typeof(Enum), typeof(DX.Int64Value), nameof(ConvertFromInt64Value), nameof(ConvertToInt64Value)),
    new(typeof(Enum), typeof(DX.IntegerValue), nameof(ConvertFromIntegerValue), nameof(ConvertToIntegerValue)),
    new(typeof(Enum), typeof(DX.ByteValue), nameof(ConvertFromByteValue), nameof(ConvertToByteValue)),
    new(typeof(Enum), typeof(DX.UInt16Value), nameof(ConvertFromUInt16Value), nameof(ConvertToUInt16Value)),
    new(typeof(Enum), typeof(DX.UInt32Value), nameof(ConvertFromUInt32Value), nameof(ConvertToUInt32Value)),
    new(typeof(Enum), typeof(DX.UInt64Value), nameof(ConvertFromUInt64Value), nameof(ConvertToUInt64Value)),
    new(typeof(Enum), typeof(DX.OpenXmlLeafTextElement), nameof(ConvertFromOpenXmlLeafTextElement), nameof(ConvertToOpenXmlLeafTextElement)),
    new(typeof(Enum), typeof(DX.OpenXmlLeafElement), nameof(ConvertFromOpenXmlLeafElement), nameof(ConvertToOpenXmlLeafElement)),
    new(typeof(Enum), typeof(string), nameof(ConvertFromString), nameof(ConvertToString)),
  ];

  private static readonly ConversionMethodInfo[] stringConversions =
  [
    new(typeof(string), typeof(DX.EnumValue<>), nameof(ConvertFromOpenXmlEnumValueToString), nameof(ConvertToOpenXmlEnumValueFromString)),
  ];

  /// <summary>
  /// Initializes the conversion maps for <see cref="EnumTypeConverter"/>.
  /// </summary>
  /// <remarks>Call before converting enums from known model assemblies. Register additional enum types with <see cref="RegisterEnumType"/>.</remarks>
  public static void Init()
  {
    BaseConverter.RegisterConversionMethods(typeof(EnumTypeConverter), supportedConversions);
    BaseConverter.RegisterConversionMethods(typeof(EnumTypeConverter), stringConversions);
    RegisterGeneratedEnumValues();
    PopulateEnumMappings();
  }

  private static partial void RegisterGeneratedEnumValues();

  /// <summary>
  /// Pre-populates enum mappings for registered enums decorated with OpenXml enum mapping attributes.
  /// </summary>
  private static void PopulateEnumMappings()
  {
    foreach (var entry in enumMetadata.ToArray())
    {
      if (entry.Value.OpenXmlTypes.Length == 0)
        continue;

      GetEnumValuesMapToStringType(entry.Key);
      var targetTypes = entry.Value.OpenXmlTypes.Concat(entry.Value.Fields.Values
        .SelectMany(field => field.Values)
        .Select(attribute => attribute.OpenXmlType)
        .Where(type => type != null)
        .Cast<Type>()).Distinct();
      foreach (var targetType in targetTypes)
      {
        if (targetType.GetInterface("IEnumValue") == null)
          continue;
        GetEnumValuesMapToEnumValuesType(entry.Key, targetType);
        GetOpenXmlEnumValuesMapToString(targetType);
      }
    }
  }

  /// <summary>
  /// Returns all available types for an assembly, skipping entries that failed to load.
  /// </summary>
  /// <param name="assembly">The assembly to inspect.</param>
  /// <returns>Types that were successfully loaded.</returns>
  private static IEnumerable<Type> GetTypesSafe(Assembly assembly)
  {
    if (assembly == null)
      throw new ArgumentNullException(nameof(assembly));

    try
    {
      return assembly.GetTypes();
    }
    catch (ReflectionTypeLoadException ex)
    {
      return ex.Types.Where(type => type != null)!;
    }
  }

  private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, EnumMetadata> enumMetadata = new();

  /// <summary>
  /// Registers an enum whose assembly was not known when the converter was generated.
  /// Registration reads its mapping attributes once, before conversion.
  /// </summary>
  /// <param name="modelEnumType">The enum type to register.</param>
  public static void RegisterEnumType(Type modelEnumType)
  {
    if (modelEnumType == null)
      throw new ArgumentNullException(nameof(modelEnumType));
    if (!modelEnumType.IsEnum)
      throw new ArgumentException("The type must be an enum.", nameof(modelEnumType));

    lock (enumMetadata)
    {
      if (!enumMetadata.ContainsKey(modelEnumType))
        enumMetadata.TryAdd(modelEnumType, new EnumMetadata(modelEnumType));
    }
  }

  private static void RegisterEnumAssembly(Assembly assembly)
  {
    foreach (var type in GetTypesSafe(assembly).Where(type => type.IsEnum))
      RegisterEnumType(type);
  }

  private static EnumMetadata GetEnumMetadata(Type modelEnumType)
  {
    if (!enumMetadata.TryGetValue(modelEnumType, out var metadata))
      throw new InvalidOperationException($"Enum type {modelEnumType} is not registered. Call EnumTypeConverter.RegisterEnumType before conversion.");
    return metadata;
  }

  private sealed class EnumMetadata
  {
    public EnumMetadata(Type type)
    {
      IsFlags = type.IsDefined(typeof(FlagsAttribute), false);
      OpenXmlTypes = type.GetCustomAttributes<OpenXmlEnumTypeAttribute>().Select(attribute => attribute.OpenXmlType).ToArray();
      Fields = type.GetFields(BindingFlags.Public | BindingFlags.Static).ToDictionary(field => field.Name, field => new EnumFieldMetadata(field));
    }

    public bool IsFlags { get; }
    public Type[] OpenXmlTypes { get; }
    public Dictionary<string, EnumFieldMetadata> Fields { get; }
  }

  private sealed class EnumFieldMetadata
  {
    public EnumFieldMetadata(FieldInfo field)
    {
      Field = field;
      Values = field.GetCustomAttributes<OpenXmlEnumValueAttribute>(true).ToArray();
      var property = field.CustomAttributes.FirstOrDefault(attribute => attribute.AttributeType.FullName == "DocumentModel.OpenXmlPropertyAttribute");
      if (property != null)
      {
        if (property.ConstructorArguments.Count == 1 && property.ConstructorArguments[0].ArgumentType == typeof(string))
          PropertyName = property.ConstructorArguments[0].Value as string;
        else if (property.ConstructorArguments.Count >= 2 && property.ConstructorArguments[1].ArgumentType == typeof(string))
          PropertyName = property.ConstructorArguments[1].Value as string;
      }
    }

    public FieldInfo Field { get; }
    public OpenXmlEnumValueAttribute[] Values { get; }
    public string? PropertyName { get; }
  }

  /// <summary>
  /// Helper class that holds the mapping between model enum values and OpenXml enum values, along with their default values
  /// (if they are declared).
  /// </summary>
  public class EnumValuesMap: BiDiDictionary<object, object>
  {
    /// <summary>
    /// Default ModelEnumValue.
    /// </summary>
    public object? DefaultModelEnumValue { get; set; }
    /// <summary>
    /// Default OpenXmlEnumValue.
    /// </summary>
    public object? DefaultOpenXmlEnumValue { get; set; }
  }

  /// <summary>
  /// Maps enum types to their name-value bidirectional dictionaries.
  /// The key is the (model enum Type, OpenXml enumValues type) pair,
  /// and the value is a BiDiDictionary mapping model enum values to OpenXml EnumValues objects.
  /// </summary>
  private static readonly System.Collections.Concurrent.ConcurrentDictionary<(Type, Type), EnumValuesMap> mappingEnumValues = new();

  internal static bool TryGetMappedEnumValue(Type modelType, Type openXmlType, object openXmlValue, out object modelValue)
  {
    if (mappingEnumValues.TryGetValue((modelType, openXmlType), out var map) &&
        map.TryGetValue1(openXmlValue, out modelValue))
      return true;

    modelValue = null!;
    return false;
  }

  /// <summary>
  /// Maps enum types to their name-value bidirectional dictionaries for string conversions.
  /// The key is the model enum Type, and the value is a BiDiDictionary mapping model enum values to string values.
  /// </summary>
  private static readonly Dictionary<Type, EnumValuesMap> enumValuesToString = new();

  /// <summary>
  /// Creates a mapping between model enum values and target type values.
  /// Target type can be either OpenXml EnumValues type, OpenXml EnumValue&lt;&gt; type, or String type,
  /// and the mapping is created based on the attributes on the model enum fields and the structure of the target type.
  /// </summary>
  /// <param name="modelEnumType">The model enum type.</param>
  /// <param name="targetType">The target type.</param>
  /// <returns>Mapping between model enum values and OpenXml enum values.</returns>
  /// <exception cref="InvalidOperationException"></exception>
  private static EnumValuesMap GetEnumValuesMap(Type modelEnumType, Type targetType)
  {
    if (modelEnumType == typeof(string))
      return GetOpenXmlEnumValuesMapToString(targetType);
    if (targetType == typeof(String))
      return GetEnumValuesMapToStringType(modelEnumType);
    if (targetType.Name.StartsWith("EnumValue`"))
      return GetEnumValuesMapToEnumValuesType(modelEnumType, targetType.GenericTypeArguments[0]);
    if (targetType.GetInterface("IEnumValue") != null)
      return GetEnumValuesMapToEnumValuesType(modelEnumType, targetType);
    throw new InvalidOperationException($"Unsupported target type {targetType.Name} for enum mapping.");
  }


  /// <summary>
  /// Creates a mapping between model enum values and string values.
  /// </summary>
  /// <param name="modelEnumType">The model enum type.</param>
  /// <returns>Mapping between model enum values and string values.</returns>
  /// <exception cref="InvalidOperationException"></exception>
  private static EnumValuesMap GetEnumValuesMapToStringType(Type modelEnumType)
  {
    var metadata = GetEnumMetadata(modelEnumType);
    if (enumValuesToString.TryGetValue(modelEnumType, out var cachedMap))
      return cachedMap;
    var modelEnumFields = metadata.Fields.Values.Select(field => field.Field).ToArray();
    if (modelEnumFields.Length == 0)
      throw new InvalidOperationException($"Public static fields of type {modelEnumType} not found.");

    if (!enumValuesToString.TryGetValue(modelEnumType, out var enumValuesMap))
    {
      enumValuesMap = new EnumValuesMap();
      foreach (var modelEnumField in modelEnumFields)
      {
        var modelEnumValue = modelEnumField.GetValue(null)!;
        string mappedName = metadata.Fields[modelEnumField.Name].Values.FirstOrDefault()?.EnumValueName ??
                            modelEnumField.Name;
        enumValuesMap.Add(modelEnumValue, mappedName);
      }
      if (metadata.IsFlags)
      {
        var existingValues = new HashSet<long>(modelEnumFields
          .Select(value => Convert.ToInt64(value.GetValue(null))));
        var flagValues = modelEnumFields
          .Select(value => Convert.ToInt64(value.GetValue(null)))
          .Where(value => value != 0)
          .Distinct()
          .ToArray();

        if (flagValues.Length < 63)
        {
          var combinationCount = 1L << flagValues.Length;
          for (var mask = 1L; mask < combinationCount; mask++)
          {
            long combinedValue = 0;
            for (var index = 0; index < flagValues.Length; index++)
            {
              if ((mask & (1L << index)) != 0)
                combinedValue |= flagValues[index];
            }

            if (combinedValue == 0 || !existingValues.Add(combinedValue))
              continue;

            var combinedEnum = Enum.ToObject(modelEnumType, combinedValue);
            enumValuesMap.Add(combinedEnum, combinedEnum.ToString()!);
          }
        }
        else
        {
          long combinedValue = 0;
          foreach (var value in flagValues)
            combinedValue |= value;

          if (combinedValue != 0 && existingValues.Add(combinedValue))
          {
            var combinedEnum = Enum.ToObject(modelEnumType, combinedValue);
            enumValuesMap.Add(combinedEnum, combinedEnum.ToString()!);
          }
        }
      }
      enumValuesToString[modelEnumType] = enumValuesMap;
    }
    return enumValuesMap;
  }


  /// <summary>
  /// Creates a mapping between OpenXml enum values and strings .
  /// </summary>
  /// <param name="openXmlEnumValuesType">The OpenXml enum values type.</param>
  /// <returns>Mapping between OpenXml enum values and strings.</returns>
  /// <exception cref="InvalidOperationException"></exception>
  private static EnumValuesMap GetOpenXmlEnumValuesMapToString(Type openXmlEnumValuesType)
  {

    var openXmlEnumValuesProps = openXmlEnumValuesType.GetProperties(BindingFlags.Public | BindingFlags.Static);
    if (openXmlEnumValuesProps.Length == 0)
      throw new InvalidOperationException($"Public static properties of type {openXmlEnumValuesType} not found.");

    if (!enumValuesToString.TryGetValue(openXmlEnumValuesType, out var enumValuesMap))
    {
      enumValuesMap = new EnumValuesMap();
      foreach (var openXmlEnumValuesProp in openXmlEnumValuesProps)
      {
        var openXmlEnumValue = openXmlEnumValuesProp.GetValue(null)!;
        string mappedName = openXmlEnumValuesProp.Name;
        enumValuesMap.Add(openXmlEnumValue, mappedName);
      }
      enumValuesToString[openXmlEnumValuesType] = enumValuesMap;
    }
    return enumValuesMap;
  }

  /// <summary>
  /// Creates a mapping between model enum values and OpenXml enum values.
  /// </summary>
  /// <param name="modelEnumType">The model enum type.</param>
  /// <param name="openXmlEnumValuesType">The OpenXml enum values type.</param>
  /// <returns>Mapping between model enum values and OpenXml enum values.</returns>
  /// <exception cref="InvalidOperationException"></exception>
  private static EnumValuesMap GetEnumValuesMapToEnumValuesType(Type modelEnumType, Type openXmlEnumValuesType)
  {
    var metadata = GetEnumMetadata(modelEnumType);
    if (!mappingEnumValues.TryGetValue((modelEnumType, openXmlEnumValuesType), out var enumValuesMap))
    {
      var openXmlEnumProperties = openXmlEnumValuesType.GetProperties(BindingFlags.Public | BindingFlags.Static)
        .ToDictionary(prop => prop.Name, prop => prop);
      if (openXmlEnumProperties.Count == 0)
        throw new InvalidOperationException($"Public static properties of type {openXmlEnumValuesType} not found.");
      var modelEnumFields = metadata.Fields.Values.ToArray();
      if (modelEnumFields.Length == 0)
        throw new InvalidOperationException($"Public static fields of type {modelEnumType} not found.");
      enumValuesMap = new EnumValuesMap();
      foreach (var field in modelEnumFields)
      {
        var modelEnumField = field.Field;
        var foundEnumValueAttribute = field.Values.FirstOrDefault(a => a.OpenXmlType == null || a.OpenXmlType == openXmlEnumValuesType);
        bool isDefault = foundEnumValueAttribute?.IsDefault == true;
        var mappedName = foundEnumValueAttribute?.EnumValueName ?? field.PropertyName;
        if (mappedName == null || mappedName == string.Empty)
          mappedName = modelEnumField.Name;
        if (!openXmlEnumProperties.TryGetValue(mappedName, out var openXmlProperty))
          continue;
        //throw new InvalidOperationException(
        //  $"Enum value '{mappedName}' not found in Enum type '{openXmlEnumValuesType.Name}'.");

        var modelEnumValue = modelEnumField.GetValue(null)!;
        var openXmlEnumValue = openXmlProperty.GetValue(null)!;
        enumValuesMap.Add(modelEnumValue, openXmlEnumValue);
        if (isDefault)
        {
          enumValuesMap.DefaultModelEnumValue = modelEnumValue;
          enumValuesMap.DefaultOpenXmlEnumValue = openXmlEnumValue;
        }
      }
      mappingEnumValues[(modelEnumType, openXmlEnumValuesType)] = enumValuesMap;
    }
    return enumValuesMap;
  }

  #region EnumValue<> conversion.

  /// <summary>
  /// Converts an OpenXml EnumValue to Enum.
  /// </summary>
  /// <param name="openXmlEnumValue">The openXmlEnumValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromEnumValue(object? openXmlEnumValue, Type modelEnumType)
  {
    if (openXmlEnumValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var openXmlType = openXmlEnumValue.GetType();
    if (!openXmlType.Name.StartsWith("EnumValue`"))
      throw new InvalidOperationException($"{openXmlType.Name} is not OpenXml EnumValue<> type .");

    var valProp = openXmlType.GetProperty("Value");
    if (valProp == null)
      throw new InvalidOperationException($"EnumValue of type {openXmlType} does not have a Value property");

    var valObject = valProp.GetValue(openXmlEnumValue)!;
    var openXmlEnumValuesObject = valProp.GetValue(openXmlEnumValue);
    if (openXmlEnumValuesObject == null)
      return null;

    var openXmlEnumValuesType = openXmlEnumValuesObject.GetType();
    var enumValuesMap = GetEnumValuesMap(modelEnumType, openXmlEnumValuesType);
    var enumValue = enumValuesMap.GetValue1(valObject);
    return (Enum)enumValue;
  }

  /// <summary>
  /// Creates an OpenXml EnumValue from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <param name="openXmlType">The target OpenXmlValues type for the created EnumValue instance. Must be of OpenXml EnumValue type.</param>
  /// <returns>A new EnumValue, or null if the input is null.</returns>
  private static object? ConvertToEnumValue(Enum? value, Type openXmlType)
  {
    if (value == null) return null;

    Type? openXmlEnumValuesType;
    if (openXmlType.Implements(typeof(DX.IEnumValue)))
    {
      openXmlEnumValuesType = openXmlType;
      var modelEnumType = value.GetType()!;
      var enumValuesMap = GetEnumValuesMap(modelEnumType, openXmlEnumValuesType);
      var openXmlEnumValuesObject = enumValuesMap.GetValue2(value);
      return openXmlEnumValuesObject;

    }
    else
    {
      var openXmlEnumValueType = openXmlType;
      while (openXmlEnumValueType.Name.StartsWith("EnumValue`"))
      {
        if (openXmlEnumValueType.BaseType == null || openXmlEnumValueType.BaseType == typeof(object))
          throw new InvalidOperationException($"Invalid EnumValue type {openXmlEnumValueType.Name}.");

        openXmlEnumValueType = openXmlEnumValueType.BaseType;
      }

      openXmlEnumValuesType = openXmlEnumValueType.GenericTypeArguments.FirstOrDefault();
      if (openXmlEnumValuesType == null)
        throw new InvalidOperationException(
          $"EnumValue type {openXmlEnumValueType.Name} does not have a generic argument.");
      var modelEnumType = value.GetType()!;
      var enumValuesMap = GetEnumValuesMap(modelEnumType, openXmlEnumValuesType);
      var openXmlEnumValuesObject = enumValuesMap.GetValue2(value);
      var result = (DX.OpenXmlSimpleType)Activator.CreateInstance(openXmlType)!;
      var valProp = openXmlType.GetProperty("Value");
      if (valProp == null)
        throw new InvalidOperationException($"EnumValue of type {openXmlType} does not have a Value property");

      valProp.SetValue(result, openXmlEnumValuesObject);
      return result;
    }
  }

  #endregion

  #region IEnumValue conversion.

  /// <summary>
  /// Converts an OpenXml IEnumValue to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromIEnumValue(DX.IEnumValue? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var openXmlType = openXmlValue.GetType();

    var enumValuesMap = GetEnumValuesMap(modelEnumType, openXmlType);
    var enumValue = enumValuesMap.GetValue1(openXmlValue);
    return (Enum)enumValue;
  }

  /// <summary>
  /// Converts default value from an OpenXml IEnumValue to Enum.
  /// </summary>
  /// <param name="openXmlType">The type of the OpenXml IEnumValue.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertDefaultFromIEnumValue(Type openXmlType, Type modelEnumType)
  {
    var enumValuesMap = GetEnumValuesMap(modelEnumType, openXmlType);
    return (Enum?)enumValuesMap.DefaultModelEnumValue;
  }

  /// <summary>
  /// Creates an OpenXml IEnumValue from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <param name="openXmlType">The target OpenXmlValues type for the created IEnumValue instance. Must be of OpenXml IEnumValue type.</param>
  /// <returns>A new IEnumValue, or null if the input is null.</returns>
  private static DX.IEnumValue? ConvertToIEnumValue(Enum? value, Type openXmlType)
  {
    if (value == null) return null;

    if (openXmlType.GetInterface("IEnumValue") == null)
      throw new InvalidOperationException($"Invalid IEnumValue type {openXmlType.Name}.");

    var modelEnumType = value.GetType()!;
    var enumValuesMap = GetEnumValuesMap(modelEnumType, openXmlType);
    if (value.Equals(enumValuesMap.DefaultModelEnumValue)) // it can't be ==
      return null;
    var result = (DX.IEnumValue)enumValuesMap.GetValue2(value);
    return result;
  }

  #endregion

  #region ByteValue conversion.

  /// <summary>
  /// Converts an OpenXml ByteValue to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromByteValue(DX.ByteValue? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml ByteValue from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new ByteValue, or null if the input is null.</returns>
  private static DX.ByteValue? ConvertToByteValue(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.ByteValue(Convert.ToByte(value));
    return result;
  }

  #endregion

  #region UInt16Value conversion.

  /// <summary>
  /// Converts an OpenXml UInt16Value to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromUInt16Value(DX.UInt16Value? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml UInt16Value from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new UInt16Value, or null if the input is null.</returns>
  private static DX.UInt16Value? ConvertToUInt16Value(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.UInt16Value(Convert.ToUInt16(value));
    return result;
  }

  #endregion

  #region UInt32Value conversion.

  /// <summary>
  /// Converts an OpenXml UInt32Value to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromUInt32Value(DX.UInt32Value? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml UInt32Value from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new UInt32Value, or null if the input is null.</returns>
  private static DX.UInt32Value? ConvertToUInt32Value(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.UInt32Value(Convert.ToUInt32(value));
    return result;
  }

  #endregion

  #region UInt64Value conversion.

  /// <summary>
  /// Converts an OpenXml UInt64Value to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromUInt64Value(DX.UInt64Value? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml UInt64Value from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new UInt64Value, or null if the input is null.</returns>
  private static DX.UInt64Value? ConvertToUInt64Value(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.UInt64Value(Convert.ToUInt64(value));
    return result;
  }

  #endregion

  #region SByteValue conversion.

  /// <summary>
  /// Converts an OpenXml SByteValue to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromSByteValue(DX.SByteValue? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml SByteValue from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new SByteValue, or null if the input is null.</returns>
  private static DX.SByteValue? ConvertToSByteValue(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.SByteValue(Convert.ToSByte(value));
    return result;
  }

  #endregion

  #region Int16Value conversion.

  /// <summary>
  /// Converts an OpenXml Int16Value to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromInt16Value(DX.Int16Value? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml Int16Value from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new Int16Value, or null if the input is null.</returns>
  private static DX.Int16Value? ConvertToInt16Value(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.Int16Value(Convert.ToInt16(value));
    return result;
  }

  #endregion

  #region Int32Value conversion.

  /// <summary>
  /// Converts an OpenXml Int32Value to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromInt32Value(DX.Int32Value? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml Int32Value from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new Int32Value, or null if the input is null.</returns>
  private static DX.Int32Value? ConvertToInt32Value(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.Int32Value(Convert.ToInt32(value));
    return result;
  }

  #endregion


  #region Int64Value conversion.

  /// <summary>
  /// Converts an OpenXml Int64Value to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromInt64Value(DX.Int64Value? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml Int64Value from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new Int64Value, or null if the input is null.</returns>
  private static DX.Int64Value? ConvertToInt64Value(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.Int64Value(Convert.ToInt64(value));
    return result;
  }

  #endregion

  #region IntegerValue conversion.

  /// <summary>
  /// Converts an OpenXml Integer to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromIntegerValue(DX.IntegerValue? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var intValue = openXmlValue.Value;

    return (Enum)Enum.ToObject(modelEnumType, intValue);
  }

  /// <summary>
  /// Creates an OpenXml IntegerValue from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new Int64Value, or null if the input is null.</returns>
  private static DX.IntegerValue? ConvertToIntegerValue(Enum? value)
  {
    if (value == null) return null;

    var result = new DX.IntegerValue(Convert.ToInt64(value));
    return result;
  }

  #endregion

  #region ValueType conversion.

  /// <summary>
  /// Converts ValueType value to Enum.
  /// </summary>
  /// <param name="value">The value to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  public static Enum? ConvertFromValueType(ValueType? value, Type modelEnumType)
  {
    if (value == null) return null;

    if (value is DX.IEnumValue iEnumValue)
      return ConvertFromIEnumValue(iEnumValue, modelEnumType);

    var enumValue = Enum.ToObject(modelEnumType, value);
    return (Enum)enumValue;

  }

  /// <summary>
  /// Creates a ValueType value from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <param name="valueType">The target ValueType for the conversion.</param>
  /// <returns>A new ValueType, or null if the input is null.</returns>
  public static ValueType? ConvertToValueType(Enum? value, Type valueType)
  {
    if (value == null) return null;

    if (valueType.GetInterface("IEnumValue") != null)
      return (ValueType?)ConvertToIEnumValue(value, valueType);

    var result = Enum.ToObject(valueType, value);
    return (ValueType)result;
  }

  #endregion

  #region String conversion.

  /// <summary>
  /// Converts an OpenXml String to Enum.
  /// </summary>
  /// <param name="value">The value to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromString(String? value, Type modelEnumType)
  {
    if (value == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    if (int.TryParse(value, out var intValue))
    {
      var enumValue = Enum.ToObject(modelEnumType, intValue);
      return (Enum)enumValue;
    }

    var enumValuesMap = GetEnumValuesMap(modelEnumType, typeof(string));
    if (enumValuesMap.TryGetValue1(enumValuesMap, out var result))
      return (Enum)result;
    if (Int32.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out intValue))
    {
      var enumValue = Enum.ToObject(modelEnumType, intValue);
      return (Enum)enumValue;
    }

    if (modelEnumType.TryParseEnum(value, out var enumResult))
      return (Enum)enumResult!;

    return null;
  }

  /// <summary>
  /// Returns the name from the matching OpenXmlEnumValueAttribute, or the enum value's name if no attribute matches.
  /// </summary>
  /// <param name="value">The Enum value to get the OpenXml name for.</param>
  /// <param name="openXmlType">The target type used to select a mapping.</param>
  /// <returns>The OpenXml name, or null if the input is null.</returns>
  private static String? GetEnumOpenXmlName(Enum? value, Type openXmlType)
  {
    if (value == null) return null;

    var name = value.ToString();
    var metadata = GetEnumMetadata(value.GetType());
    if (metadata.Fields.TryGetValue(name, out var field))
    {
      var attribute = field.Values.FirstOrDefault(item => item.OpenXmlType == null || item.OpenXmlType == openXmlType);
      if (attribute != null)
        return attribute.EnumValueName;
    }

    return name;
  }

  /// <summary>
  /// Creates an OpenXml String from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <returns>A new String, or null if the input is null.</returns>
  private static String? ConvertToString(Enum? value)
  {
    if (value == null) return null;

    var result = Convert.ToInt32(value);
    return result.ToString();
  }

  #endregion

  #region OpenXmlLeafTextElement conversion.

  /// <summary>
  /// Converts an OpenXml OpenXmlLeafTextElement to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromOpenXmlLeafTextElement(DX.OpenXmlLeafTextElement? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var valText = openXmlValue.Text;
    if (string.IsNullOrEmpty(valText))
      return null;
    if (Int32.TryParse(valText, out var intValue))
    {
      var enumValue = Enum.ToObject(modelEnumType, intValue);
      return (Enum)enumValue;
    }
    var enumValuesMap = GetEnumValuesMap(modelEnumType, typeof(string));
    if (enumValuesMap.TryGetValue1(enumValuesMap, out var result))
      return (Enum)result;
    if (Int32.TryParse(valText, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out intValue))
    {
      var enumValue = Enum.ToObject(modelEnumType, intValue);
      return (Enum)enumValue;
    }

    if (modelEnumType.TryParseEnum(valText, out var enumResult))
      return (Enum)enumResult!;

    return null;
  }

  /// <summary>
  /// Creates an OpenXmlLeafTextElement from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <param name="openXmlType">The target OpenXmlValues type for the created EnumValue instance. Must be of OpenXml EnumValue type.</param>
  /// <returns>A new EnumValue, or null if the input is null.</returns>
  private static DX.OpenXmlLeafTextElement? ConvertToOpenXmlLeafTextElement(Enum? value, Type openXmlType)
  {
    if (value == null) return null;

    var result = (DX.OpenXmlLeafTextElement)Activator.CreateInstance(openXmlType)!;
    var textValue = EnumTypeConverter.ConvertToString(value) ?? "";
    result.Text = textValue;
    return result;
  }

  #endregion

  #region OpenXmlLeafElement conversion.

  /// <summary>
  /// Converts an OpenXml OpenXmlLeafElement to Enum.
  /// </summary>
  /// <param name="openXmlValue">The openXmlValue to convert.</param>
  /// <param name="modelEnumType">The target model type for the conversion. It must be an enum type</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  private static Enum? ConvertFromOpenXmlLeafElement(DX.OpenXmlLeafElement? openXmlValue, Type modelEnumType)
  {
    if (openXmlValue == null) return null;

    if (!modelEnumType.IsEnum)
      throw new InvalidOperationException($"Target model type {modelEnumType.Name} is not an enum.");

    var openXmlType = openXmlValue.GetType();
    var valProp = openXmlType.GetProperty("Value") ?? openXmlType.GetProperty("Val");
    if (valProp == null)
      throw new InvalidOperationException($"EnumValue of type {openXmlType} does not have a Value property");

    var valObject = valProp.GetValue(openXmlValue);
    if (valObject == null)
      return (Enum?)ConvertDefaultFromIEnumValue(valProp.PropertyType.GetNotNullableType(),  modelEnumType);
    return (Enum?)ConvertFrom(valObject, modelEnumType);
  }

  /// <summary>
  /// Creates an OpenXmlLeafElement from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <param name="openXmlType">The target OpenXmlValues type for the created EnumValue instance. Must be of OpenXml EnumValue type.</param>
  /// <returns>A new EnumValue, or null if the input is null.</returns>
  private static DX.OpenXmlLeafElement? ConvertToOpenXmlLeafElement(Enum? value, Type openXmlType)
  {
    if (value == null) return null;

    var result = (DX.OpenXmlLeafElement)Activator.CreateInstance(openXmlType)!;
    var valProp = openXmlType.GetProperty("Value") ?? openXmlType.GetProperty("Val");
    if (valProp == null)
      throw new InvalidOperationException($"EnumValue of type {openXmlType} does not have a Value property");

    var openXmlValType = valProp.PropertyType;
    var targetInstance = Activator.CreateInstance(openXmlValType)!;
    var targetInstanceType = targetInstance.GetType();
    var valueProp = targetInstanceType.GetProperty("Value") ?? targetInstanceType.GetProperty("Val");
    if (valueProp == null)
      throw new InvalidOperationException($"EnumValue of type {targetInstanceType} does not have a Value property");

    object? targetValue = null;
    if (valueProp.PropertyType.GetInterface("IEnumValue") != null)
      targetValue = EnumTypeConverter.ConvertToIEnumValue(value, valueProp.PropertyType);
    else if (valueProp.PropertyType == typeof(string))
      targetValue = EnumTypeConverter.ConvertToString(value)?.ToLowerFirst();
    else
      targetValue = Int32Converter.ConvertTo(Convert.ToInt32(value), valueProp.PropertyType);
    if (targetValue!=null)
    {
      valueProp.SetValue(targetInstance, targetValue);
      valProp.SetValue(result, targetInstance);
    }
    return result;
  }

  #endregion


  #region EnumValue<> conversion.

  /// <summary>
  /// Converts an OpenXml EnumValue to Enum.
  /// </summary>
  /// <param name="openXmlEnumValue">The openXmlEnumValue to convert.</param>
  /// <returns>The Enum value, or null if the element has no content.</returns>
  public static string? ConvertFromOpenXmlEnumValueToString(DX.OpenXmlSimpleType? openXmlEnumValue)
  {
    if (openXmlEnumValue == null) return null;

    var openXmlType = openXmlEnumValue.GetType();
    if (!openXmlType.Name.StartsWith("EnumValue`"))
      throw new InvalidOperationException($"{openXmlType.Name} is not OpenXml EnumValue<> type .");

    var valProp = openXmlType.GetProperty("Value");
    if (valProp == null)
      throw new InvalidOperationException($"EnumValue of type {openXmlType} does not have a Value property");

    var valObject = valProp.GetValue(openXmlEnumValue)!;
    var openXmlEnumValuesObject = valProp.GetValue(openXmlEnumValue);
    if (openXmlEnumValuesObject == null)
      return null;

    var openXmlEnumValuesType = openXmlEnumValuesObject.GetType();
    var enumValuesMap = GetEnumValuesMap(typeof(string), openXmlEnumValuesType);
    var str = enumValuesMap.GetValue2(valObject);
    return (string)str;
  }

  /// <summary>
  /// Creates an OpenXml EnumValue from an Enum value.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <param name="openXmlType">The target OpenXmlValues type for the created EnumValue instance. Must be of OpenXml EnumValue type.</param>
  /// <returns>A new EnumValue, or null if the input is null.</returns>
  public static DX.OpenXmlSimpleType? ConvertToOpenXmlEnumValueFromString(string? value, Type openXmlType)
  {
    if (value == null) return null;

    if (!openXmlType.Name.StartsWith("EnumValue`"))
      throw new InvalidOperationException($"Invalid EnumValue type {openXmlType.Name}.");

    var openXmlEnumValuesType = openXmlType.GenericTypeArguments.FirstOrDefault();
    if (openXmlEnumValuesType == null)
      throw new InvalidOperationException($"EnumValue type {openXmlType.Name} does not have a generic argument.");

    var modelEnumType = value.GetType()!;
    var enumValuesMap = GetEnumValuesMap(modelEnumType, openXmlEnumValuesType);
    var openXmlEnumValuesObject = enumValuesMap.GetValue1(value);
    var result = (DX.OpenXmlSimpleType)Activator.CreateInstance(openXmlType)!;
    var valProp = openXmlType.GetProperty("Value");
    if (valProp == null)
      throw new InvalidOperationException($"EnumValue of type {openXmlType} does not have a Value property");

    valProp.SetValue(result, openXmlEnumValuesObject);
    return result;
  }

  #endregion

  #region Generic OpenXml conversion methods

  /// <summary>
  /// Attempts to convert an Enum value to the specified target type using standard type conversion, returning a boolean to indicate success or failure.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <param name="targetType">The target type to convert to.</param>
  /// <param name="result">The converted value, or null if the conversion failed.</param>
  /// <returns>True if the conversion was successful; otherwise, false.</returns>
  public static bool TryConvertTo(object? value, Type targetType, out object? result)
  {
    using var timer = new DirectCallTimer(typeof(EnumTypeConverter));
    return BaseConverter.TryConvertTo(value, targetType, out result);
  }

  /// <summary>
  /// Attempts to convert the specified value to the specified target type.
  /// </summary>
  /// <remarks>This method utilizes a predefined conversion map to determine how to convert the value to the
  /// target type. It is important to ensure that the target type is compatible with the provided value to avoid
  /// conversion failures.</remarks>
  /// <param name="value">The object to convert. This can be null, in which case the conversion will not be performed.</param>
  /// <param name="targetType">The type to which the value should be converted. This must be a valid type that the conversion supports.</param>
  /// <param name="result">When this method returns, contains the converted value if the conversion was successful; otherwise, it will be
  /// null.</param>
  /// <returns>true if the conversion was successful; otherwise, false.</returns>
  public static bool TryConvertFrom(object? value, Type targetType, out object? result)
  {
    using var timer = new DirectCallTimer(typeof(EnumTypeConverter));
    try
    {
      return BaseConverter.TryConvertFrom(value, targetType, out result);
    }
    catch
    {
      result = null;
      return false;
    }
  }

  /// <summary>
  /// Converts an Enum value to the specified target type using standard type conversion.
  /// </summary>
  /// <param name="value">The Enum value to convert.</param>
  /// <param name="targetType">The target type to convert to.</param>
  /// <returns>The converted value, or null if the input is null.</returns>
  public static object? ConvertTo(object? value, Type targetType)
  {
    using var timer = new DirectCallTimer(typeof(EnumTypeConverter), "object, Type");
    return BaseConverter.ConvertTo(value, targetType);
  }

  /// <summary>
  /// Converts the specified value to a nullable 32-bit integer, if a supported conversion exists.
  /// </summary>
  /// <param name="value">The value to convert to an <see cref="Enum"/>. Can be <see langword="null"/>.</param>
  /// <param name="targetType">The target type to convert to.</param>
  /// <returns>A nullable 32-bit integer representing the converted value, or <see langword="null"/> if <paramref name="value"/>
  /// is <see langword="null"/>.</returns>
  public static object? ConvertFrom(object? value, Type targetType)
  {
    using var timer = new DirectCallTimer(typeof(EnumTypeConverter), "object, Type");
    return BaseConverter.ConvertFrom(value, targetType);
  }

  #endregion
}
