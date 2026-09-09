namespace DocumentModel.Drawings;
/// <summary>
///   Defines the Highlight class.
/// </summary>
[OpenXmlType(typeof(DXD.Highlight))]
[DataContract]
[XmlRoot("Highlight", Namespace = "DocumentModel.Drawings")]
public partial class Highlight : ModelElement<DXD.Highlight>
{
  /// <summary>
  ///   Highlight color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Color2Type))]
  public AnyColor? Color
  {
    get => GetElement<AnyColor?, DXD.Color2Type>(ref _Color, GetBackstageElement());
    set => SetProperty(ref _Color, value);
  }
  private AnyColor? _Color;
}