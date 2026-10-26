namespace DocumentModel.DocumentProperties;
/// <summary>
///   Represents a heading pair, indicating the conceptual grouping of document sections and the number of parts in each group.
///   Used in document property metadata to describe logical document structure for navigation and summary purposes.
/// </summary>
[DataContract]
[XmlRoot("HeadingPair", Namespace = "DocumentModel")]
public partial class HeadingPair : ModelElement, IEquatable<HeadingPair>, ICollectionItem
{
  /// <summary>
  /// Default constructor. Needed to allow adding items.
  /// </summary>
  public HeadingPair() { }

  /// <summary>
  /// No backstage object type can be provided.
  /// </summary>
  public override Type? BackstageObjectType => null;

  /// <summary>
  ///   The name or label of the heading group (e.g., "Chapter", "Section").
  /// </summary>
  [DataMember]
  public string? Name
  {
    get => _Name;
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   The number of parts or sections associated with the heading group.
  /// </summary>
  [DataMember]
  public int? Number
  {
    get => _Number;
    set => SetProperty(ref _Number, value);
  }
  private int? _Number;

  /// <summary>
  ///   Determines whether the specified <see cref = "HeadingPair"/> is equal to the current instance.
  /// </summary>
  /// <param name = "other">The <see cref = "HeadingPair"/> to compare with the current instance.</param>
  /// <returns>True if the name and number are equal; otherwise, false.</returns>
  public bool Equals(HeadingPair? other)
  {
    return Name == other?.Name && Number == other?.Number;
  }

  /// <summary>
  ///   Determines whether the specified object is equal to the current <see cref = "HeadingPair"/> instance.
  /// </summary>
  /// <param name = "obj">The object to compare with the current instance.</param>
  /// <returns>True if the object is a <see cref = "HeadingPair"/> with the same values; otherwise, false.</returns>
  public override bool Equals(object? obj)
  {
    if (obj is null)
      return false;
    if (obj.GetType() != GetType())
      return false;
    return Equals((HeadingPair)obj);
  }
}