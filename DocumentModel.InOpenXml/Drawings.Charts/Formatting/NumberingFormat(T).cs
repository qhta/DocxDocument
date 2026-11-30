namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents the number formatting options for chart values or labels.
///   This class allows specifying a custom format code and whether the format is linked to the source data.
/// </summary>
[ChildOf(typeof(CategoryAxis))]
[ChildOf(typeof(DataLabel))]
[ChildOf(typeof(DataLabels))]
[ChildOf(typeof(DateAxis))]
[ChildOf(typeof(SeriesAxis))]
[ChildOf(typeof(TrendlineLabel))]
[ChildOf(typeof(ValueAxis))]
public partial class NumberingFormat<T> : ModelElement<T> where T : DX.OpenXmlElement
{
  /// <summary>
  ///   Format code that defines how numbers are displayed, such as currency, percentage, or custom patterns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberingFormat.FormatCode))]
  public string? FormatCode
  {
    get => GetProperty(ref _FormatCode);
    set => SetProperty(ref _FormatCode, value);
  }
  private string? _FormatCode;

  /// <summary>
  ///   Indicates whether the number format is linked to the source data.
  ///   If true, the format will automatically update to match the source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberingFormat.SourceLinked))]
  public bool? SourceLinked
  {
    get => GetProperty(ref _SourceLinked);
    set => SetProperty(ref _SourceLinked, value);
  }
  private bool? _SourceLinked;
}

/// <summary>
/// Represents the numbering format for a document element in the DocumentFormat.OpenXml.Drawing.Charts namespace.
/// </summary>
[OpenXmlType(typeof(DXDC.NumberingFormat))]
[DataContract]
[XmlRoot("NumberingFormat", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(CategoryAxis))]
[ChildOf(typeof(DataLabel))]
[ChildOf(typeof(DataLabels))]
[ChildOf(typeof(DateAxis))]
[ChildOf(typeof(SeriesAxis))]
[ChildOf(typeof(TrendlineLabel))]
[ChildOf(typeof(ValueAxis))]
public partial class NumberingFormat : NumberingFormat<DXDC.NumberingFormat>
{
}

/// <summary>
/// Represents the numbering format for a document element in the DocumentFormat.OpenXml.Office2013.Drawing.Charts namespace.
/// </summary>
[OpenXmlType(typeof(DXO13DC.NumberingFormat))]
[DataContract]
[XmlRoot("NumberingFormat3", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(CatAxisExtension))]
[ChildOf(typeof(DateAxExtension))]
[ChildOf(typeof(SerAxExtension))]
[ChildOf(typeof(ValAxExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class NumberingFormat3 : NumberingFormat<DXO13DC.NumberingFormat>
{
}