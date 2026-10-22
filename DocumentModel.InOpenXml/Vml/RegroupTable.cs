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
[DirectAccess(false)]
public partial class RegroupTable: ModelElementCollection<Entry, DXVO.RegroupTable, DXVO.Entry>
{
  /// <summary>
  ///   Specifies how VML extension elements are handled during processing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.RegroupTable.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty(ref _Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

}

