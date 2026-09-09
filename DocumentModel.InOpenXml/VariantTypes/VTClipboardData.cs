namespace DocumentModel.VariantTypes;
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

/// <summary>
///   Clipboard Data.
/// </summary>
[DataContract]
[XmlRoot("VTClipboardData", Namespace = "DocumentModel.VariantTypes")]
public partial class VTClipboardData : ModelElement
{
  /// <summary>
  ///   Format Attribute
  /// </summary>
  [OpenXmlNotMapped]
 public Int32? Format
 {
   get => _Format;
   set => SetProperty(ref _Format, value);
 }
 private Int32? _Format;

 /// <summary>
  ///   size
  /// </summary>
  [OpenXmlNotMapped]
  public UInt32? Size
  {
    get => _Size;
    set => SetProperty(ref _Size, value);
  }
  private UInt32? _Size;
}