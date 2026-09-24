namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a change to table properties, used in <see cref = "TableProperties"/>.
///   This class annotates <see cref = "PreviousTableProperties"/> with author, date, and annotation identifier, enabling tracking and management of property revisions for tables.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.PreviousTableProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.TablePropertiesChange))]
[DataContract]
[XmlRoot("TablePropertiesChange", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableProperties<>))]
[ChildOf(typeof(CurrentTableProperties<>))]
[ChildOf(typeof(TableProperties))]
public partial class TablePropertiesChange : IdentifiedChange<DXW.TablePropertiesChange>
{
  /// <summary>
  ///   Annotation identifier for the change, used to uniquely identify the revision.
  /// </summary>
  public string? AnnotationId
  {
    get => GetProperty(ref _AnnotationId);
    set => SetProperty(ref _AnnotationId, value);
  }
  private string? _AnnotationId;
  /// <summary>
  ///   Previous table properties before the change, enabling comparison and tracking of revisions.
  /// </summary>
  public PreviousTableProperties? PreviousTableProperties
  {
    get => GetProperty(ref _PreviousTableProperties);
    set => SetProperty(ref _PreviousTableProperties, value);
  }
  private PreviousTableProperties? _PreviousTableProperties;
}
