namespace DocumentModel.Math;
/// <summary>
///   This element specifies properties such as ctrlPr that can be stored on the Subscript object.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.SubscriptProperties))]
[DataContract]
[XmlRoot("SubscriptProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Subscript))]
public partial class SubscriptProperties : MathElementProperties<DXM.SubscriptProperties>
{

}
