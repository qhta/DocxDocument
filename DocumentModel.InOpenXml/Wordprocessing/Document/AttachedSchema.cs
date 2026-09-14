using DocumentFormat.OpenXml;

namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents an attached XML schema reference in a WordprocessingML document, enabling association of custom XML schemas with the document for validation and data binding.
/// </summary>
[OpenXmlType(typeof(DXW.AttachedSchema))]
[DataContract]
[XmlRoot("AttachedSchema", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
public partial class AttachedSchema : ModelElement<DXW.AttachedSchema>
{
  /// <summary>
  ///   The URI of the attached XML schema associated with the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.AttachedSchema.Val))]
  public string? Uri
  {
    get => GetProperty(ref _Uri, GetBackstageObject()?.Val);
    set => SetProperty(ref _Uri, value);
  }
  private string? _Uri;

  /// <summary>
  /// Returns a string representation of the current object.
  /// </summary>
  /// <returns>A string that represents the URI associated with this instance.</returns>
  public override string? ToString()
  {
    return _Uri;
  }

  /// <summary>
  /// Implicitly converts an AttachedSchema instance to its URI string.
  /// </summary>
  /// <param name = "attachedSchema">Schema instance to convert</param>
  public static implicit operator string(AttachedSchema attachedSchema) => attachedSchema.Uri!;
  /// <summary>
  /// Implicitly converts a URI string to an AttachedSchema instance.
  /// </summary>
  /// <param name = "uri">URI string to convert</param>
  public static implicit operator AttachedSchema(string uri) => new AttachedSchema
  {
    Uri = uri
  };
}