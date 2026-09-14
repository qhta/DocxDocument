namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the settings for inverting solid fill format for negative data points.
///   This class defines the shape properties used when the fill is inverted.
/// </summary>
[OpenXmlType(typeof(DXO10DC.InvertSolidFillFormat))]
[DataContract]
[XmlRoot("InvertSolidFillFormat", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(BarSerExtension))]
[ChildOf(typeof(BubbleSerExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class InvertSolidFillFormat: ModelElement<DXO10DC.InvertSolidFillFormat>
{
  /// <summary>
  ///   Shape properties applied when the solid fill is inverted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.InvertSolidFillFormat.ShapeProperties))]
  [OpenXmlType(typeof(DXO10DC.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;
}