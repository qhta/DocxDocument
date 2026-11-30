namespace DocumentModel.DocumentProperties;
/// <summary>
///   Represents a collection of heading pair values, typically used for document property metadata.
/// </summary>
[SimpleType]
[DataContract]
[XmlRoot("HeadingPairs", Namespace = "DocumentModel")]
public partial class HeadingPairs : ElementCollection<HeadingPair>, IEquatable<HeadingPairs>
{
  /// <summary>
  /// Default constructor. Needed to allow adding items.
  /// </summary>
  public HeadingPairs() { }

  /// <summary>
  /// No backstage object type can be provided.
  /// </summary>
  public override Type? BackstageObjectType => null;

  /// <summary>
  /// Can't create BackstageObject here
  /// </summary>
  public override object? GetBackstageObject(bool createIfNotExists, [CallerMemberName] string context = "")
  {
    return base.GetBackstageObject(false);
  }

  /// <summary>
  ///   Determines whether the specified object is equal to the current HeadingPairs collection.
  /// </summary>
  /// <param name = "obj">The object to compare with the current collection.</param>
  /// <returns>True if the specified object is a HeadingPairs collection with the same sequence of values; otherwise, false.</returns>
  public override bool Equals(object? obj)
  {
    if (obj is HeadingPairs other)
      return Equals(other);
    return false;
  }

  /// <summary>
  ///   Determines whether the specified HeadingPairs collection is equal to the current collection.
  /// </summary>
  /// <param name = "other">The HeadingPairs collection to compare with the current collection.</param>
  /// <returns>True if the collections contain the same sequence of values; otherwise, false.</returns>
  public bool Equals(HeadingPairs? other)
  {
    if (other == null)
      return false;
    if (this.Items.Count != other.Items.Count)
      return false;
    for (int i = 0; i < this.Items.Count; i++)
    {
      if (!this.Items[i].Equals(other.Items[i]))
        return false;
    }
    return true;
  }
}