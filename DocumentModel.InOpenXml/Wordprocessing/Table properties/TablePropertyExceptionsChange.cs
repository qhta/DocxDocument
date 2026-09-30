namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a change to table property exceptions, used in <see cref = "TablePropertyExceptions"/>.
/// This class annotates <see cref = "PreviousTablePropertyExceptions"/> with author, date, and annotation identifier, enabling tracking and management of property revisions for table-level exceptions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.PreviousTablePropertyExceptions</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.TablePropertyExceptionsChange))]
[DataContract]
[XmlRoot("TablePropertyExceptionsChange", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(TablePropertyExceptions))]
public partial class TablePropertyExceptionsChange : IdentifiedChange<DXW.TablePropertyExceptionsChange>
{
  ///// <summary>
  ///// Annotation identifier for the change, used to uniquely identify the revision.
  ///// </summary>
  //[DataMember]
  //[OpenXmlProperty(nameof(DXW.TablePropertyExceptionsChange.Id))]
  //public string? AnnotationId
  //{
  //  get => GetProperty(ref _AnnotationId);
  //  set => SetProperty(ref _AnnotationId, value);
  //}
  //private string? _AnnotationId;

  /// <summary>
  /// Previous table-level property exceptions before the change, enabling comparison and tracking of revisions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePropertyExceptionsChange.PreviousTablePropertyExceptions))]
  public PreviousTablePropertyExceptions? PreviousTablePropertyExceptions
  {
    get => GetProperty(ref _PreviousTablePropertyExceptions);
    set => SetProperty(ref _PreviousTablePropertyExceptions, value);
  }
  private PreviousTablePropertyExceptions? _PreviousTablePropertyExceptions;
}
