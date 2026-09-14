namespace DocumentModel.Vml;

/// <summary>
///   Shape Grouping History.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Entry</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXVO.RegroupTable))]
[DataContract]
[XmlRoot("RegroupTable", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(ShapeLayout))]
public partial class RegroupTable: ModelElement<DXVO.RegroupTable>
{
  /// <summary>
  ///   Specifies how VML extension elements are handled during processing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.RegroupTable.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Contains the collection of regrouping history entries for shape groups.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXVO.Entry))]
  public Entries? Entries
  {
    get => _Entries;
    set => SetProperty(ref _Entries, value);
  }
  private Entries? _Entries;
}
