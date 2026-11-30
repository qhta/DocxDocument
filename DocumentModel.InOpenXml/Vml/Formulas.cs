namespace DocumentModel.Vml;
/// <summary>
///   Defines the Formulas Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Formula</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.Formulas))]
[DataContract]
[XmlRoot("Formulas", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeType))]
public partial class Formulas : ModelElementCollection<Formula, DXV.Formulas, DXV.Formula>
{
  /// <summary>
  /// Initializes a new instance of the Formulas class with default settings.
  /// </summary>
  public Formulas(): base() { }

  /// <summary>
  /// Initializes a new instance of the Formulas class with the specified parent element and Open XML composite element.
  /// </summary>
  /// <param name="parent">The parent model element.</param>
  /// <param name="openXmlElement">The Open XML composite element.</param>
  public Formulas(DM.ModelElement parent, DXV.Formulas? openXmlElement) : base(parent, openXmlElement) { }

  /// <summary>
  /// Initializes a new instance of the Formulas class with the specified collection of Formula items.
  /// </summary>
  /// <param name="items">The collection of Formula items to initialize the Formulas class with.</param>
  public Formulas(IEnumerable<Formula> items) : base(items) { }
}
