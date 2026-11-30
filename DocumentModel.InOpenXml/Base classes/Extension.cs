namespace DocumentModel.Drawings;
/// <summary>
///   Represents an extension element for adding additional information to other elements.
/// </summary>
[OpenXmlType(typeof(DXD.Extension))]
public partial class Extension<T> : ModelElement<T>, IExtension where T : DX.OpenXmlElement
{
  /// <summary>
  ///   Uri string that identifies the extension resource or schema.
  /// </summary>
  [XmlAttribute]
  public UriString? Uri
  {
    get => GetProperty(ref _Uri);
    set => SetProperty(ref _Uri, value);
  }
  private UriString? _Uri;
}

/// <summary>
/// Concrete class for Extension, representing an extension element for adding additional information to other elements without specifying a particular type parameter.
/// </summary>
[DataContract]
[XmlRoot("Extension", Namespace = "DocumentModel")]
public partial class Extension : Extension<DX.OpenXmlElement>
{
}