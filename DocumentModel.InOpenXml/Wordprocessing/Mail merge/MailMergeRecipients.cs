namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the recipients for a mail merge operation in a WordprocessingML document.
/// This class provides a property for a single data source record, enabling advanced configuration and management of recipient data for mail merge processes.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.SingleDataSourceRecord</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOW.MailMergeRecipients))]
[DataContract]
[XmlRoot("MailMergeRecipients", Namespace = "DocumentModel.Wordprocessing")]
public partial class MailMergeRecipients : ModelElementCollection<SingleDataSourceRecord, DXOW.MailMergeRecipients, DXOW.SingleDataSourceRecord>
{
}
