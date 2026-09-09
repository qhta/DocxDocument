namespace DocumentModel.VariantTypes;
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

/// <summary>
///   Binary Versioned Stream.
/// </summary>
[DataContract]
[XmlRoot("VTVStreamData", Namespace = "DocumentModel.VariantTypes")]
public partial class VTVStreamData : ModelElement
{
  /// <summary>
  ///   VSTREAM Version Attribute
  /// </summary>
  [OpenXmlNotMapped]
  public string? Version
  {
    get => _Version;
    set => SetProperty(ref _Version, value);
  }
  private string? _Version;
}