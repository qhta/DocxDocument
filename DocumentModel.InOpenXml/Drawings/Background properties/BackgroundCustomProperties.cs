namespace DocumentModel.Drawings;
/// <summary>
/// Represents custom background properties, including an optional list of OfficeArt extensions for additional customization.
/// </summary>
[OpenXmlType(typeof(DXO21DL.BackgroundCustomProperties))]
[DataContract]
[XmlRoot("BackgroundCustomProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(LiveFeedBackgroundProperties))]
public partial class BackgroundCustomProperties : ModelElement<DXO21DL.BackgroundCustomProperties>
{
}