namespace DocumentModel;

/// <summary>
/// Represents an immutable wrapper for a Uri string value, providing value-based equality and encapsulation for
/// Uri-related operations.
/// </summary>
/// <remarks>The UriString struct is designed to encapsulate a Uri as a string, allowing for comparison and
/// hashing based on the underlying string value. It can represent a null, empty, or any valid Uri string. This type is
/// useful when you need to distinguish between an unset Uri (null) and an empty or specific Uri value, and when you
/// want to use value semantics for Uri strings in collections or equality checks.</remarks>
public readonly partial struct UriString : IEquatable<UriString>
{
  private readonly string? value;

  /// <summary>
  /// Initializes a new instance of the UriString class with the specified UriString string value.
  /// </summary>
  /// <param name="value">The UriString string to be encapsulated. Can be null to represent an empty or unspecified UriString.</param>
  public UriString(string? value)
  {
    this.value = value;
  }

  /// <summary>
  /// Determines whether the current UriString instance is empty (i.e., has no value).
  /// </summary>
  /// <returns></returns>
  public bool IsEmpty() => String.IsNullOrEmpty(value);

  /// <summary>
  /// Returns the string representation of the current object.
  /// </summary>
  /// <returns>A string that represents the current value, or null if the value is not set.</returns>
  public override string? ToString()
  {
    return value;
  }

  /// <summary>
  /// Parses the specified string value into a UriString instance.
  /// </summary>
  /// <param name="value">The string value to parse into a UriString.</param>
  /// <returns>A UriString instance representing the specified value.</returns>
  public static UriString Parse(string? value)
  {
    return new UriString(value);
  }
  /// <summary>
  /// Attempts to parse the specified string value into a UriString instance.
  /// </summary>
  /// <param name="value">The string value to parse into a UriString.</param>
  /// <param name="result">When this method returns, contains the UriString value equivalent to the string contained in <paramref name="value"/>, if the conversion succeeded, or an empty UriString if the conversion failed.</param>
  /// <returns>true if the string was converted successfully; otherwise, false.</returns>
  public static bool TryParse(string? value, out UriString result)
  {
    result = new UriString(value);
    return true;
  }

  #region IEquatable<UriString> Members

  /// <summary>
  /// Determines whether the current instance and the specified <see cref="UriString"/> have the same value.
  /// </summary>
  /// <param name="other">The <see cref="UriString"/> instance to compare with the current instance.</param>
  /// <returns>true if the value of the current instance equals the value of <paramref name="other"/>; otherwise, false.</returns>
  public bool Equals(UriString other)
  {
    return value == other.value;
  }

  /// <summary>
  /// Determines whether the specified object is equal to the current UriString instance.
  /// </summary>
  /// <param name="obj">The object to compare with the current UriString instance.</param>
  /// <returns>true if the specified object is a UriString and is equal to the current instance; otherwise, false.</returns>
  public override bool Equals(object? obj)
  {
    return obj is UriString other && Equals(other);
  }

  /// <summary>
  /// Serves as the default hash function for the object.
  /// </summary>
  /// <returns>A 32-bit signed integer hash code representing the current object. Returns 0 if the underlying value is null.</returns>
  public override int GetHashCode()
  {
    return (value != null ? value.GetHashCode() : 0);
  }
  #endregion

  /// <summary>
  /// Defines an implicit conversion from a UriString instance to a string. This allows a UriString to be used wherever a string is expected, returning the underlying string value or null if the UriString is empty.
  /// </summary>
  /// <param name="uriString">The UriString instance to convert to a string.</param>
  public static implicit operator string?(UriString? uriString)
  {
    return uriString?.ToString();
  }

  /// <summary>
  /// Defines an implicit conversion from a string to a UriString instance. This allows a string to be used wherever a UriString is expected, creating a new UriString instance with the provided string value.
  /// </summary>
  /// <param name="value">The string value to convert to a UriString.</param>
  public static implicit operator UriString?(string? value)
  {
    return value != null ? new UriString(value) : null;
  }
}
