namespace DocumentModel.Wordprocessing;

/// <summary>
///  Grid Column Definition.
/// </summary>
[OpenXmlType(typeof(DXW.GridColumn))]
[DataContract]
[XmlRoot("GridColumn", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(PreviousTableGrid))]
[ChildOf(typeof(TableGrid))]
public partial class GridColumn: ModelElement<DXW.GridColumn>
{
  /// <summary>
  ///   Grid Column Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.GridColumn.Width))]
  public Twips? Width
  {
    get => GetProperty<Twips>(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private Twips? _Width;
}