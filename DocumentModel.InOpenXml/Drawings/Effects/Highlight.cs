namespace DocumentModel.Drawings;
/// <summary>
///   Defines the Highlight class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Highlight))]
[DataContract]
[XmlRoot("Highlight", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartsStyle.TextCharacterPropertiesType))]
[ChildOf(typeof(DefaultRunProperties))]
[ChildOf(typeof(EndParagraphRunProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
public partial class Highlight : ModelElement<DXD.Highlight>
{
  /// <summary>
  ///   Highlight color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Color2Type))]
  public AnyColor? Color
  {
    get => GetElement<AnyColor?, DXD.Color2Type>(ref _Color, GetBackstageObject());
    set => SetProperty(ref _Color, value);
  }
  private AnyColor? _Color;
}
