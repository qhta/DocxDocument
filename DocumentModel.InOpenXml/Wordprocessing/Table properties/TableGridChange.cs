namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents revision information for table grid column definitions in a Wordprocessing document.
/// This class provides properties for annotation identification and previous table grid configuration, enabling tracking and management of grid revisions.
/// </summary>
[OpenXmlType(typeof(DXW.TableGridChange))]
[DataContract]
[XmlRoot("TableGridChange", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableGridChange: ModelElement<DXW.TableGridChange>
{
  /// <summary>
  /// Annotation identifier for the table grid change, used to uniquely identify the revision.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableGridChange.Id))]
  public string? AnnotationId
  {
    get => GetProperty(ref _AnnotationId, GetBackstageElement()?.Id);
    set => SetProperty(ref _AnnotationId, value);
  }
  private string? _AnnotationId;

  /// <summary>
  /// Previous table grid configuration before the change, enabling comparison and tracking of grid revisions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableGridChange.PreviousTableGrid))]
  public PreviousTableGrid? PreviousTableGrid
  {
    get => GetProperty<PreviousTableGrid>(ref _PreviousTableGrid, GetBackstageElement()?.PreviousTableGrid);
    set => SetProperty(ref _PreviousTableGrid, value);
  }
  private PreviousTableGrid? _PreviousTableGrid;
}