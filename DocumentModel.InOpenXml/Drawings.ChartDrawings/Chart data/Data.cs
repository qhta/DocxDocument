namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents embedded data stored directly within a chart definition.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.NumericDimension</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.StringDimension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Data))]
[DataContract]
[XmlRoot("Data", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ChartData))]
public partial class Data: ModelElement<DXO16DCD.Data>
{
  /// <summary>
  /// Specifies the unique identifier of the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Data.Id))]
  public UInt32? Id
  {
    get => GetProperty<uint>(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;

  /// <summary>
  /// Specifies the numeric dimension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NumericDimension))]
  public NumericDimension? NumericDimension
  {
    get => GetElement<NumericDimension?, DXO16DCD.NumericDimension>(ref _NumericDimension, GetBackstageObject());
    set => SetProperty(ref _NumericDimension, value);
  }
  private NumericDimension? _NumericDimension;

  /// <summary>
  /// Specifies the string dimension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.StringDimension))]
  public StringDimension? StringDimension
  {
    get => GetElement<StringDimension?, DXO16DCD.StringDimension>(ref _StringDimension, GetBackstageObject());
    set => SetProperty(ref _StringDimension, value);
  }
  private StringDimension? _StringDimension;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
