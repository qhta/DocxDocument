namespace DocumentModel.Drawings;
/// <summary>
///   Represents a reference to a predecessor drawing element.
/// </summary>
[OpenXmlType(typeof(DXO16D.PredecessorDrawingElementReference))]
[DataContract]
[XmlRoot("PredecessorDrawingElementReference", Namespace = "DocumentModel.Drawings")]
public partial class PredecessorDrawingElementReference : ModelElement<DXO16D.PredecessorDrawingElementReference>
{
  /// <summary>
  ///   Identifier of the predecessor drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16D.PredecessorDrawingElementReference.Pred))]
  public string? Predecessor
  {
    get => GetProperty(ref _Predecessor, GetBackstageElement()?.Pred);
    set => UpdateField(ref _Predecessor, value);
  }
  private string? _Predecessor;
}