namespace DocumentModel.Wordprocessing.Vml;
using DocumentModel.Vml;

/// <summary>
/// Represents the base definition for a picture bullet in a WordprocessingML document.
/// This class provides properties for various VML shapes and image elements that can be used as the visual representation of a picture bullet, enabling advanced customization of list bullets using images and vector graphics.
/// </summary>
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
   get => GetElement<Group?, DXV.Group>(ref _Group, GetBackstageElement());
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
   get => GetElement<ImageFile?, DXV.ImageFile>(ref _ImageFile, GetBackstageElement());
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
   get => GetElement<Line?, DXV.Line>(ref _Line, GetBackstageElement());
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
   get => GetElement<Oval?, DXV.Oval>(ref _Oval, GetBackstageElement());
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
   get => GetElement<PolyLine?, DXV.PolyLine>(ref _PolyLine, GetBackstageElement());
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
   get => GetElement<Rectangle?, DXV.Rectangle>(ref _Rectangle, GetBackstageElement());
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
   get => GetElement<RoundRectangle?, DXV.RoundRectangle>(ref _RoundRectangle, GetBackstageElement());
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
   get => GetElement<Shape?, DXV.Shape>(ref _Shape, GetBackstageElement());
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
   get => GetElement<ShapeType?, DXV.Shapetype>(ref _ShapeType, GetBackstageElement());
   set => SetProperty(ref _ShapeType, value);
 }
 private ShapeType? _ShapeType;
}