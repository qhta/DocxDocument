using System.Diagnostics.CodeAnalysis;

namespace DocumentModel;

/// <summary>
/// Enumeration representing True, False, or Blank values.
/// </summary>
public struct TSBoolean: IEquatable<TSBoolean>
{
  private readonly byte _value;

  /// <summary>
  /// Indicates a negative or disabled state.
  /// </summary>
  public static readonly TSBoolean False = new TSBoolean(0);

  /// <summary>
  /// Indicates an affirmative or enabled state.
  /// </summary>
  public static readonly TSBoolean True = new TSBoolean(1); 

  /// <summary>
  /// Indicates an indeterminate or blank state.
  /// </summary>
  public static readonly TSBoolean Undefined = new TSBoolean(2);

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name="value"></param>
  public TSBoolean(int value)
  {
    _value = (byte)value;
  }

  /// <summary>
  /// Equalizing comparer 
  /// </summary>
  /// <param name="obj"></param>
  /// <returns></returns>
  public override bool Equals([NotNullWhen(true)] object? obj)
  {
    return base.Equals(obj);
  }

  /// <summary>
  /// Indicates whether the current instance is equal to another TSBoolean instance.
  /// </summary>
  /// <param name="other">The TSBoolean instance to compare with the current instance.</param>
  /// <returns>true if the underlying values are equal; otherwise, false.</returns>
  public bool Equals(TSBoolean other)
  {
    return _value == other._value;
  }

  /// <summary>
  /// Gets hash code from value.
  /// </summary>
  /// <returns></returns>
  public override int GetHashCode()
  {
    return _value.GetHashCode();
  }

  /// <summary>
  /// Conversion from boolean to TSBoolean
  /// </summary>
  /// <param name="value">The boolean value to convert.</param>
  public static implicit operator TSBoolean(bool value) => value ? True : False;

  /// <summary>
  /// Conversion from nullable boolean to TSBoolean
  /// </summary>
  /// <param name="value">The nullable boolean value to convert.</param>
  public static implicit operator TSBoolean(bool? value) => value.HasValue ? (value.Value ? True : False) : Undefined;


  /// <summary>
  /// Conversion from ints to TSBoolean
  /// </summary>
  /// <param name="value">The integer value to convert.</param>
  public static implicit operator TSBoolean(int value) => value == 0 ? False : value == 1 ? True : Undefined;

  /// <summary>
  /// Conversion from TSBoolean to int
  /// </summary>
  /// <param name="value">The TSBoolean value to convert.</param>
  public static implicit operator int(TSBoolean value) => value._value;

  /// <summary>
  /// Conversion to string
  /// </summary>
  /// <returns>"True", "False", or "Undefined"</returns>
  public override string ToString()
  {
    return _value switch
    {
      0 => "False",
      1 => "True",
      _ => "Undefined",
    };
  }

  /// <summary>
  /// Parses string to TSBoolean
  /// </summary>
  /// <param name="str"></param>
  /// <returns></returns>
  public static TSBoolean Parse(string str)
  {
    return str switch
    {
      "False" => False,
      "True" => True,
      _ => Undefined,
    };
  }

  /// <summary>
  /// Try parses string to TSBoolean
  /// </summary>
  /// <param name="str"></param>
  /// <param name="result"></param>
  /// <returns></returns>
  public static bool TryParse(string str, out TSBoolean result)
  {
    result = str switch
    {
      "False" => False,
      "True" => True,
      _ => Undefined,
    };
    return true;

  }
}

