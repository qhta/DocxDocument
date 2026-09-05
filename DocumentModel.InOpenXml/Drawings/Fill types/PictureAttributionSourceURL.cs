namespace DocumentModel.Drawings;

/// <summary>
///   Represents a picture attribution source URL, providing an identifier for the attribution source.
/// </summary>
[OpenXmlType(typeof(DXO19D.PictureAttributionSourceURL))]
[DataContract]
[XmlRoot("PictureAttributionSourceURL", Namespace = "DocumentModel.Drawings")]
public partial class PictureAttributionSourceURL: ModelElement<DXO19D.PictureAttributionSourceURL>
{
  /// <summary>
  ///   Identifier for the picture attribution source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19D.PictureAttributionSourceURL.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;
}