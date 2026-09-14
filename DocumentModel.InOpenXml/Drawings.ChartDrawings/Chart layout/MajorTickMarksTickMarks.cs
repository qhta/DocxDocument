namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the MajorTickMarksTickMarks Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.MajorTickMarksTickMarks))]
[DataContract]
[XmlRoot("MajorTickMarksTickMarks", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Axis))]
public partial class MajorTickMarksTickMarks: ModelElement<DXO16DCD.MajorTickMarksTickMarks>
{
  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MajorTickMarksTickMarks.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}