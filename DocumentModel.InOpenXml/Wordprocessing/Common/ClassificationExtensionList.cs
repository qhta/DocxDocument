namespace DocumentModel;
/// <summary>
/// Represents a collection of classification extensions that define custom metadata classifications
/// for Office documents. Classification extensions enable organizations to implement document classification
/// schemes, sensitivity labels, and compliance metadata that integrates with Office's information protection
/// and governance features.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.ClassificationExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO21MLMD.ClassificationExtensionList))]
[DataContract]
[XmlRoot("ClassificationExtensionList", Namespace = "DocumentModel")]
[ChildOf(typeof(ClassificationLabelList))]
public partial class ClassificationExtensionList : ModelElementCollection<ClassificationExtension, DXO21MLMD.ClassificationExtensionList, DXO21MLMD.ClassificationExtension>
{
}
