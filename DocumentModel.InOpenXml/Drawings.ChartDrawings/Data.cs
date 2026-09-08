namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents embedded data stored directly within a chart definition.
/// </summary>
/// <remarks>
///   This class defines the structure for chart data that is
///   stored directly within the chart rather than referenced from external sources. Embedded data makes the
///   chart self-contained and portable, eliminating dependencies on external data sources such as spreadsheets
///   or databases. The data is organized into dimensions: numeric dimensions for continuous values (such as
///   sales figures, measurements, or quantities) and string dimensions for categorical information (such as
///   labels, dates, or category names). Each data instance has a unique identifier that distinguishes it
///   within the chart's data structure. This embedded approach is ideal for static charts or when portability
///   is more important than dynamic data updates. Unlike external data sources referenced through
///   <see cref = "ChartData.ExternalData"/>, embedded data must be manually updated if the underlying values
///   change. The dimensional structure supports various chart types including bar charts, line charts,
///   scatter plots, and more complex visualizations that require both numeric and categorical data.
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Data))]
[DataContract]
[XmlRoot("Data", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class Data: ModelElement<DXO16DCD.Data>
{
  /// <summary>
  /// Specifies the unique identifier of the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Data.Id))]
  public UInt32? Id
  {
    get => GetProperty<uint>(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private UInt32? _Id;

  /// <summary>
  /// Specifies the numeric dimension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NumericDimension))]
  public NumericDimension? NumericDimension
  {
    get => GetElement<NumericDimension?, DXO16DCD.NumericDimension>(ref _NumericDimension, GetBackstageElement());
    set => UpdateField(ref _NumericDimension, value);
  }
  private NumericDimension? _NumericDimension;

  /// <summary>
  /// Specifies the string dimension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.StringDimension))]
  public StringDimension? StringDimension
  {
    get => GetElement<StringDimension?, DXO16DCD.StringDimension>(ref _StringDimension, GetBackstageElement());
    set => UpdateField(ref _StringDimension, value);
  }
  private StringDimension? _StringDimension;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}