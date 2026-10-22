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
  [OpenXmlElement(typeof(DXVO.ShapeDefaults), Order=1)]
  public ShapeDefaults? ShapeDefaults
  {
    get => GetProperty(ref _ShapeDefaults);
    set => SetProperty(ref _ShapeDefaults, value);
  }
  private ShapeDefaults? _ShapeDefaults;

  /// <summary>
  /// Default shape layout for VML shapes in the header and footer.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.ShapeLayout), Order=2)]
  public ShapeLayout? ShapeLayout
  {
    get => GetProperty(ref _ShapeLayout);
    set => SetProperty(ref _ShapeLayout, value);
  }
  private ShapeLayout? _ShapeLayout;
}
