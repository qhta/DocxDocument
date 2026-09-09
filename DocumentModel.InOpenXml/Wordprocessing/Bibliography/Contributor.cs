namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a single contributor (author, editor, etc.).
/// </summary>
[OpenXmlType(typeof(DXB.Person))]
[DataContract]
[XmlRoot("Contributor", Namespace = "DocumentModel.Wordprocessing")]
public partial class Contributor : ModelElement<DXB.Person>
{
  /// <summary>
  ///   Gets or sets the first name.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXB.First))]
 public string? First
 {
   get => GetElement<string?, DXB.First>(ref _First, GetBackstageElement());
   set => SetProperty(ref _First, value);
 }
 private string? _First;

  /// <summary>
  ///   Gets or sets the middle name or initial.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXB.Middle))]
 public string? Middle
 {
   get => GetElement<string?, DXB.Middle>(ref _Middle, GetBackstageElement());
   set => SetProperty(ref _Middle, value);
 }
 private string? _Middle;

  /// <summary>
  ///   Gets or sets the last name (surname).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXB.Last))]
 public string? Last
 {
   get => GetElement<string?, DXB.Last>(ref _Last, GetBackstageElement());
   set => SetProperty(ref _Last, value);
 }
 private string? _Last;

  /// <summary>
  ///   Gets or sets the name suffix (Jr., Sr., III, etc.).
  /// </summary>
  [OpenXmlNotMapped]
 public string? Suffix
 {
   get => _Suffix;
   set => SetProperty(ref _Suffix, value);
 }
 private string? _Suffix;

  /// <summary>
  ///   Gets or sets the corporate or organizational name.
  /// </summary>
  [OpenXmlNotMapped]
 public string? Corporate
 {
   get => _Corporate;
   set => SetProperty(ref _Corporate, value);
 }
 private string? _Corporate;

 /// <summary>
 ///   Gets whether this is a corporate contributor.
 /// </summary>
 public bool IsCorporate => !string.IsNullOrEmpty(Corporate);
}