namespace DocumentModel.Drawings;
/// <summary>
///   Represents a stretch effect, specifying a fill rectangle for stretching content within a shape or element.
/// </summary>
[OpenXmlType(typeof(DXD.Stretch))]
[DataContract]
[XmlRoot("Stretch", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BlipFill))]
[ChildOf(typeof(DMD.Pictures.BlipFill))]
public partial class Stretch : ModelElement<DXD.Stretch>
{
  /// <summary>
  ///   Rectangle that defines the area to fill when stretching content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Stretch.FillRectangle))]
  public RelativeRectangleType? FillRectangle
  {
    get => GetProperty(ref _FillRectangle, GetBackstageObject()?.FillRectangle);
    set => SetProperty(ref _FillRectangle, value);
  }
  private RelativeRectangleType? _FillRectangle;
}