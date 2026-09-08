namespace DocumentModel.Drawings;
/// <summary>
///   Represents a reference to a style matrix entry, including index and color information in multiple color models.
/// </summary>
[OpenXmlType(typeof(DXD.StyleMatrixReferenceType))]
[DataContract]
[XmlRoot("StyleMatrixReferenceType", Namespace = "DocumentModel.Drawings")]
public partial class StyleMatrixReferenceType : ModelElement<DXD.StyleMatrixReferenceType>
{
  /// <summary>
  ///   Index into the style matrix.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.StyleMatrixReferenceType.Index))]
  public UInt32? Index
  {
    get => GetProperty(ref _Index, GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Color specified using the RGB color model with percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorType))]
  public ColorType? Color
  {
    get => GetElement<ColorType?, DXD.ColorType>(ref _Color, GetBackstageElement());
    set => UpdateField(ref _Color, value);
  }
  private ColorType? _Color;
}