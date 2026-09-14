namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Text Properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.FlatText</description></item>
/// <item><description>DocumentModel.Drawings.Shape3DType</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.TextProperties))]
[DataContract]
[XmlRoot("TextProperties", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(StyleLabel))]
public partial class TextProperties: ModelElement<DXDD.TextProperties>
{
  /// <summary>
  ///   Apply 3D shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.TextProperties.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetProperty<Shape3DType>(ref _Shape3DType, GetBackstageObject()?.Shape3DType);
    set => SetProperty(ref _Shape3DType, value);
  }
  private Shape3DType? _Shape3DType;

  /// <summary>
  ///   No text in 3D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.TextProperties.FlatText))]
  public FlatText? FlatText
  {
    get => GetProperty<FlatText>(ref _FlatText, GetBackstageObject()?.FlatText);
    set => SetProperty(ref _FlatText, value);
  }
  private FlatText? _FlatText;
}
