namespace DocumentModel.Vml;

/// <summary>
///   Shape Grouping History.
/// </summary>
[OpenXmlType(typeof(DXVO.RegroupTable))]
[DataContract]
[XmlRoot("RegroupTable", Namespace = "DocumentModel.Vml")]
public partial class RegroupTable: ModelElement<DXVO.RegroupTable>
{
  /// <summary>
  ///   Specifies how VML extension elements are handled during processing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.RegroupTable.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => _Extension ??= (ExtensionHandlingBehavior?)GetProperty<ExtensionHandlingBehavior?>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Contains the collection of regrouping history entries for shape groups.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXVO.Entry))]
  public Entries? Entries { get => _Entries; set => UpdateField(ref _Entries, value, nameof(Entries)); }

  private Entries? _Entries;
}