using DocumentModel.Wordprocessing;

namespace DocumentModel.Math;
/// <summary>
///   This element specifies an instance of mathematical text. 
///   When used independently (not inside an oMathPara) with non-mathematical text preceding and/or following it, 
///   an independent oMath is interpreted as an inline math zone. 
///   All such math zones, including equations, expressions, 
///   arrays of equations or expressions and formulas are represented by oMath blocks. 
///   When used in a display math zone (a math paragraph, oMathPara), 
///   oMath is a container for an instance of mathematical text 
///   that starts on its own line and is not an inline math zone. 
///   When an oMath block is part of a display math zone, it is not itself an inline math zone. 
///   When an oMath block is not part of a display math zone, it is interpreted as its own inline math zone. 
///   The contents of an oMath block do not differ between display zone containers and independent inline math zones.
/// </summary>
[OpenXmlType(typeof(DXM.OfficeMath))]
[DataContract]
[XmlRoot("OfficeMath", Namespace = "DocumentModel.Math")]
[DirectAccess]
[ContentProperty(nameof(Items))]
public class OfficeMath : ModelElement<DXM.OfficeMath>, ICommonMathContent, IMathParagraphContent
{

  /// <summary>
  ///  Collection of Content items, which can include various mathematical elements.
  /// </summary>
  public ContentItemsCollection Items => _Items ??= new ContentItemsCollection(this, GetBackstageElement());

  private ContentItemsCollection? _Items;


  /// <summary>
  /// Adds a new ModelElement to the paragraph's items collection.
  /// </summary>
  /// <param name="element">The ModelElement to add to the paragraph's items collection.</param>
  public void Add(ModelElement element)
  {
    Items.AddModelElement(element);
  }
}