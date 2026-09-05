using System.Reflection;

namespace DocumentModel;
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

/// <summary>
///   JSON converter factory for HexBinary and all HexBinary-derived types.
/// </summary>
public class HexBinaryJsonConverter : JsonConverterFactory
{
  public override bool CanConvert(Type typeToConvert)
  {
    return typeof(HexBinary).IsAssignableFrom(typeToConvert);
  }

  public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
  {
    var converterType = typeof(HexBinaryTypedJsonConverter<>).MakeGenericType(typeToConvert);
    return (JsonConverter)Activator.CreateInstance(converterType)!;
  }

  private class HexBinaryTypedJsonConverter<T> : JsonConverter<T> where T : HexBinary
  {
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
      if (reader.TokenType == JsonTokenType.Null)
        return null;

      if (reader.TokenType == JsonTokenType.String)
      {
        var hexString = reader.GetString();
        if (string.IsNullOrEmpty(hexString))
          return null;

        try
        {
          return CreateFromString(hexString!);
        }
        catch (InvalidOperationException ex)
        {
          throw new JsonException($"Invalid hexadecimal string '{hexString}' for {typeof(T).Name}. " +
            $"Expected even-length string with hex digits (0-9, A-F). Error: {ex.Message}", ex);
        }
        catch (FormatException ex)
        {
          throw new JsonException($"Invalid hexadecimal format in string '{hexString}' for {typeof(T).Name}. " +
            $"String must contain only valid hex characters (0-9, A-F, a-f). Error: {ex.Message}", ex);
        }
      }

      if (reader.TokenType == JsonTokenType.StartArray)
      {
        var bytes = ReadByteArray(ref reader);
        return CreateFromBytes(bytes);
      }

      throw new JsonException($"Expected string, array, or null token for {typeof(T).Name}, but got {reader.TokenType}");
    }

    public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
    {
      if (value == null)
      {
        writer.WriteNullValue();
        return;
      }

      writer.WriteStringValue(value.ToString());
    }

    private static T CreateFromString(string hexString)
    {
      if (typeof(T) == typeof(HexBinary))
        return (T)(object)new HexBinary(hexString);

      var stringCtor = typeof(T).GetConstructor([typeof(string)]);
      if (stringCtor != null)
        return (T)stringCtor.Invoke([hexString]);

      var bytes = (byte[])new HexBinary(hexString);
      return CreateFromBytes(bytes);
    }

    private static T CreateFromBytes(byte[] bytes)
    {
      if (typeof(T) == typeof(HexBinary))
        return (T)(object)new HexBinary(bytes);

      var byteArrayCtor = typeof(T).GetConstructor([typeof(byte[])]);
      if (byteArrayCtor != null)
        return (T)byteArrayCtor.Invoke([bytes]);

      throw new JsonException($"Type {typeof(T).FullName} must define a string or byte[] constructor for HexBinary JSON conversion.");
    }

    private static byte[] ReadByteArray(ref Utf8JsonReader reader)
    {
      var bytes = new List<byte>();
      while (reader.Read())
      {
        if (reader.TokenType == JsonTokenType.EndArray)
          return bytes.ToArray();

        if (reader.TokenType != JsonTokenType.Number)
          throw new JsonException($"Expected byte value in array for {typeof(T).Name}, but got {reader.TokenType}");

        if (!reader.TryGetByte(out var value))
          throw new JsonException($"Array value is out of byte range for {typeof(T).Name}");

        bytes.Add(value);
      }

      throw new JsonException($"Unexpected end of JSON while reading byte array for {typeof(T).Name}");
    }
  }
}
