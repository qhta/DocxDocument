namespace DocumentModel.DocumentProperties;

/// <summary>
/// Represents a collection of titles of parts, typically used for document property metadata.
/// </summary>
[SimpleType]
[DataContract]
[XmlRoot("TitlesOfParts", Namespace = "DocumentModel")]
public partial class TitlesOfParts: StringList, IEquatable<TitlesOfParts>, ICollection, ICollection<string>, IEquatable<StringList>, IConvertible
{
  /// <summary>
  /// Default constructor. Needed to allow adding items.
  /// </summary>
  public TitlesOfParts()
  {
  }

  /// <summary>
  ///  Initializes a new instance of the TitlesOfParts class with the specified collection of items.
  /// </summary>
  /// <param name="items"></param>
  public TitlesOfParts(IEnumerable<string> items): base(items) { }

  /// <summary>
  ///   Determines whether the specified object is equal to the current TitlesOfParts collection.
  /// </summary>
  /// <param name = "obj">The object to compare with the current collection.</param>
  /// <returns>True if the specified object is a TitlesOfParts collection with the same sequence of values; otherwise, false.</returns>
  public override bool Equals(object? obj)
  {
    if (obj is TitlesOfParts other)
      return Equals(other);
    return false;
  }

  /// <summary>
  ///   Determines whether the specified TitlesOfParts collection is equal to the current collection.
  /// </summary>
  /// <param name = "other">The TitlesOfParts collection to compare with the current collection.</param>
  /// <returns>True if the collections contain the same sequence of values; otherwise, false.</returns>
  public bool Equals(TitlesOfParts? other)
  {
    if (other == null)
      return false;
    return this.SequenceEqual(other);
  }
}