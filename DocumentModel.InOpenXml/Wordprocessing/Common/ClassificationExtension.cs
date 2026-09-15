namespace DocumentModel;
/// <summary>
///   Defines the ClassificationExtension Class.
/// </summary>
[OpenXmlType(typeof(DXO21MLMD.ClassificationExtension))]
[DataContract]
[XmlRoot("ClassificationExtension", Namespace = "DocumentModel")]
[ChildOf(typeof(ClassificationExtensionList))]
public class ClassificationExtension : ModelElement<DXO21MLMD.ClassificationExtension>
{
  /// <summary>
  /// Uri string that identifies the extension resource or schema.
  /// </summary>
  public UriString? Uri
  {
    get => GetProperty(ref _Uri, GetBackstageObject()?.Uri);
    set => SetProperty(ref _Uri, value);
  }
  private UriString? _Uri;
}