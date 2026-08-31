namespace DocumentModel.Wordprocessing;

/// <summary>
///  Grid Column Definition.
/// </summary>
[OpenXmlType(typeof(DXW.GridColumn))]
[DataContract]
[XmlRoot("GridColumn", Namespace = "DocumentModel.Wordprocessing")]
public partial class GridColumn: ModelElement<DXW.GridColumn>
{
  /// <summary>
  ///   Grid Column Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.GridColumn.Width))]
  public Twips? Width
  {
    get => _Width ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Width);
    set => UpdateField(ref _Width, value, nameof(Width));
  }

  private Twips? _Width;
}