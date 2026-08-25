namespace DocumentModel;


/// <summary>
/// Represents a DigitalSignature, typically used for document property metadata.
/// </summary>
[SimpleType]
[OpenXmlType(typeof(DigitalSignature))]
[DataContract]
[XmlRoot("DigitalSignature", Namespace = "DocumentModel")]
[JsonConverter(typeof(HexBinaryJsonConverter))]
public class DigitalSignature: HexBinary, IEquatable<DigitalSignature>
{
  /// <summary>
  /// Default constructor. Needed to allow adding items.
  /// </summary>
  public DigitalSignature()
  {
  }

  /// <summary>
  ///  Initializes a new instance of the DigitalSignature class with the specified byte array.
  /// </summary>
  /// <param name="byteArray"></param>
  public DigitalSignature(byte[] byteArray): base(byteArray) { }

  /// <summary>
  ///   Determines whether the specified object is equal to the current DigitalSignature.
  /// </summary>
  /// <param name = "obj">The object to compare with the current collection.</param>
  /// <returns>True if the specified object is a DigitalSignature with the same sequence of values; otherwise, false.</returns>
  public override bool Equals(object? obj)
  {
    if (obj is DigitalSignature other)
      return Equals(other);
    return false;
  }

  /// <summary>
  ///   Determines whether the specified DigitalSignature is equal to the current collection.
  /// </summary>
  /// <param name = "other">The DigitalSignature to compare with the current collection.</param>
  /// <returns>True if the collections contain the same sequence of values; otherwise, false.</returns>
  public bool Equals(DigitalSignature? other)
  {
    if (other == null)
      return false;
    return ((Byte[])this).SequenceEqual((Byte[])other);
  }
}