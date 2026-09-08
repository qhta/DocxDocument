namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents the properties for a miter line join in a drawing element within a Wordprocessing document.
/// This class provides configuration for the miter limit, which determines how sharp a mitered corner can be before it is beveled.
/// </summary>
[OpenXmlType(typeof(DXO10W.LineJoinMiterProperties))]
[DataContract]
[XmlRoot("LineJoinMiterProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class LineJoinMiterProperties : ModelElement<DXO10W.LineJoinMiterProperties>
{
  /// <summary>
  /// The miter limit value, specifying the maximum allowed ratio of miter length to line width before the join is beveled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.LineJoinMiterProperties.Limit))]
  public Int32? Limit
  {
    get => GetProperty(ref _Limit, GetBackstageElement()?.Limit);
    set => UpdateField(ref _Limit, value);
  }
  private Int32? _Limit;
}