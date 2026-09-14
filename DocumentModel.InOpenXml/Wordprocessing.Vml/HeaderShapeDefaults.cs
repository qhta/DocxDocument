using DocumentModel.Vml;

namespace DocumentModel.Wordprocessing.Vml;

/// <summary>
/// Represents the default properties for VML objects in the header and footer of a WordprocessingML document.
/// This class provides properties for default shape properties and layout, enabling consistent formatting and positioning of VML shapes in document headers and footers.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.ShapeDefaults</description></item>
/// <item><description>DocumentModel.Vml.ShapeLayout</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.HeaderShapeDefaults))]
[DataContract]
[XmlRoot("HeaderShapeDefaults", Namespace = "DocumentModel.Wordprocessing.Vml")]
[ChildOf(typeof(DMW.DocumentSettings))]
public partial class HeaderShapeDefaults : ModelElement<DXW.HeaderShapeDefaults>
{
  /// <summary>
  /// Default shape properties for VML shapes in the header and footer.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.ShapeDefaults))]
  public ShapeDefaults? ShapeDefaults
  {
    get => GetElement<ShapeDefaults?, DXVO.ShapeDefaults>(ref _ShapeDefaults, GetBackstageObject());
    set => SetProperty(ref _ShapeDefaults, value);
  }
  private ShapeDefaults? _ShapeDefaults;

  /// <summary>
  /// Default shape layout for VML shapes in the header and footer.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.ShapeLayout))]
  public ShapeLayout? ShapeLayout
  {
    get => GetElement<ShapeLayout?, DXVO.ShapeLayout>(ref _ShapeLayout, GetBackstageObject());
    set => SetProperty(ref _ShapeLayout, value);
  }
  private ShapeLayout? _ShapeLayout;
}
