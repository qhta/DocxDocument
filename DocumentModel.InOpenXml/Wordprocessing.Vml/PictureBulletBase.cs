namespace DocumentModel.Wordprocessing.Vml;
using DocumentModel.Vml;

/// <summary>
/// Represents the base definition for a picture bullet in a WordprocessingML document.
/// This class provides properties for various VML shapes and image elements that can be used as the visual representation of a picture bullet, enabling advanced customization of list bullets using images and vector graphics.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Group</description></item>
/// <item><description>DocumentModel.Vml.ImageFile</description></item>
/// <item><description>DocumentModel.Vml.Line</description></item>
/// <item><description>DocumentModel.Vml.Oval</description></item>
/// <item><description>DocumentModel.Vml.PolyLine</description></item>
/// <item><description>DocumentModel.Vml.Rectangle</description></item>
/// <item><description>DocumentModel.Vml.RoundRectangle</description></item>
/// <item><description>DocumentModel.Vml.Shape</description></item>
/// <item><description>DocumentModel.Vml.ShapeType</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.PictureBulletBase))]
[DataContract]
[XmlRoot("PictureBulletBase", Namespace = "DocumentModel.Wordprocessing.Vml")]
public partial class PictureBulletBase : ModelElement<DXW.PictureBulletBase>
{
 /// <summary>
 /// VML group element containing multiple shapes or elements for the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.Group))]
 public Group? Group
 {
   get => GetElement(ref _Group, GetBackstageObject(), typeof(DXV.Group));
   set => SetProperty(ref _Group, value);
 }
 private Group? _Group;

 /// <summary>
 /// Image file element specifying the image used for the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.ImageFile))]
 public ImageFile? ImageFile
 {
   get => GetElement(ref _ImageFile, GetBackstageObject(), typeof(DXV.ImageFile));
   set => SetProperty(ref _ImageFile, value);
 }
 private ImageFile? _ImageFile;

 /// <summary>
 /// VML line element used as the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.Line))]
 public Line? Line
 {
   get => GetElement(ref _Line, GetBackstageObject(), typeof(DXV.Line));
   set => SetProperty(ref _Line, value);
 }
 private Line? _Line;

 /// <summary>
 /// VML oval element used as the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.Oval))]
 public Oval? Oval
 {
   get => GetElement(ref _Oval, GetBackstageObject(), typeof(DXV.Oval));
   set => SetProperty(ref _Oval, value);
 }
 private Oval? _Oval;

 /// <summary>
 /// VML polyline element used as the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.PolyLine))]
 public PolyLine? PolyLine
 {
   get => GetElement(ref _PolyLine, GetBackstageObject(), typeof(DXV.PolyLine));
   set => SetProperty(ref _PolyLine, value);
 }
 private PolyLine? _PolyLine;

 /// <summary>
 /// VML rectangle element used as the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.Rectangle))]
 public Rectangle? Rectangle
 {
   get => GetElement(ref _Rectangle, GetBackstageObject(), typeof(DXV.Rectangle));
   set => SetProperty(ref _Rectangle, value);
 }
 private Rectangle? _Rectangle;

 /// <summary>
 /// VML round rectangle element used as the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.RoundRectangle))]
 public RoundRectangle? RoundRectangle
 {
   get => GetElement(ref _RoundRectangle, GetBackstageObject(), typeof(DXV.RoundRectangle));
   set => SetProperty(ref _RoundRectangle, value);
 }
 private RoundRectangle? _RoundRectangle;

 /// <summary>
 /// VML shape element used as the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.Shape))]
 public Shape? Shape
 {
   get => GetElement(ref _Shape, GetBackstageObject(), typeof(DXV.Shape));
   set => SetProperty(ref _Shape, value);
 }
 private Shape? _Shape;

 /// <summary>
 /// VML shape type element defining the template for the picture bullet.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXV.Shapetype))]
 public ShapeType? ShapeType
 {
   get => GetElement(ref _ShapeType, GetBackstageObject(), typeof(DXV.Shapetype));
   set => SetProperty(ref _ShapeType, value);
 }
 private ShapeType? _ShapeType;
}
