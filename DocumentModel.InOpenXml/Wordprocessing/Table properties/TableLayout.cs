namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the table layout settings for a table in a Wordprocessing document.
/// This class provides a property for specifying the layout type, enabling control over table rendering and structure (such as fixed or auto layout).
/// </summary>
[OpenXmlType(typeof(DXW.TableLayout))]
[DataContract]
[XmlRoot("TableLayout", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableProperties<>))]
[ChildOf(typeof(CurrentTableProperties<>))]
[ChildOf(typeof(PreviousTableProperties))]
[ChildOf(typeof(PreviousTablePropertyExceptions))]
[ChildOf(typeof(TableProperties))]
[ChildOf(typeof(TablePropertyExceptions))]
public partial class TableLayout: ModelElement<DXW.TableLayout>
{
  /// <summary>
  /// Table layout setting, specifying the type of layout algorithm used for the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableLayout.Type))]
  public TableLayoutType? Type
  {
    get => GetProperty<TableLayoutType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private TableLayoutType? _Type;
}