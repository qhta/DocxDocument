namespace DocumentModel.Drawings;

/// <summary>
/// Represents an extension for connector locking, allowing additional properties or graphics to be associated with a connector lock.
/// </summary>
[OpenXmlType(typeof(DXD.ConnectorLockingExtension))]
[DataContract]
[XmlRoot("ConnectorLockingExtension", Namespace = "DocumentModel.Drawings")]
public partial class ConnectorLockingExtension: ModelElement<DXD.ConnectorLockingExtension>, IExtension
{
  /// <summary>
  /// Graphic element associated with the connector locking extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Graphic))]
  public Graphic? Graphic
  {
    get => GetElement<Graphic?, DXD.Graphic>(ref _Graphic, GetBackstageElement());
    set => UpdateField(ref _Graphic, value);
  }
  private Graphic? _Graphic;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectorLockingExtension.Uri))]
  public UriString? Uri
  {
    get => GetProperty<UriString>(ref _Uri, GetBackstageElement()?.Uri);
    set => UpdateField(ref _Uri, value);
  }
  private UriString? _Uri;
}