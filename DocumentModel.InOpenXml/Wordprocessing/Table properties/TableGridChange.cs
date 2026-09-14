namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents revision information for table grid column definitions in a Wordprocessing document.
/// This class provides properties for annotation identification and previous table grid configuration, enabling tracking and management of grid revisions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.PreviousTableGrid</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.TableGridChange))]
[DataContract]
[XmlRoot("TableGridChange", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(TableGrid))]
public partial class TableGridChange: ModelElement<DXW.TableGridChange>
{
  /// <summary>
  /// Annotation identifier for the table grid change, used to uniquely identify the revision.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableGridChange.Id))]
  public string? AnnotationId
  {
    get => GetProperty(ref _AnnotationId, GetBackstageObject()?.Id);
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
    get => GetProperty<PreviousTableGrid>(ref _PreviousTableGrid, GetBackstageObject()?.PreviousTableGrid);
    set => SetProperty(ref _PreviousTableGrid, value);
  }
  private PreviousTableGrid? _PreviousTableGrid;
}
