namespace DocumentModel.Wordprocessing.Vml;

/// <summary>
/// Represents a border type definition in a WordprocessingML document.
/// This class provides properties for border style, width, and shadow effect, enabling advanced formatting and visual separation of document content.
/// </summary>
[OpenXmlType(typeof(DXVW.BorderType))]
[DataContract]
[XmlRoot("Border", Namespace = "DocumentModel.Vml")]
public partial class Border: ModelElement<DXVW.BorderType>
{
  /// <summary>
  /// Border style, specifying the type of border (e.g., single, double, dashed).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVW.BorderType.Type))]
  public BorderType? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private BorderType? _Type;

  /// <summary>
  /// Border width, specified as a 64-bit integer value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVW.BorderType.Width))]
  public Int64? Width
  {
    get => GetProperty(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private Int64? _Width;

  /// <summary>
  /// Indicates whether the border has a shadow effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.BorderType.Shadow))]
  public bool? Shadow
  {
    get => GetProperty<bool>(ref _Shadow, GetBackstageObject()?.Shadow);
    set => SetProperty(ref _Shadow, value);
  }
  private bool? _Shadow;
}