using DocumentModel.Drawings.Diagrams;

namespace DocumentModel.Drawings;

using Math = System.Math;

/// <summary>
/// Specifies a gray scale effect. Converts all effect color values to a shade of gray, corresponding to their luminance. Effect alpha (opacity) values are unaffected
/// </summary>
[OpenXmlType(typeof(DXD.Grayscale))]
[DataContract]
public class Grayscale : ModelElement<DXD.Grayscale>
{

}