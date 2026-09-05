namespace DocumentModel.Vml;

/// <summary>
///   Shape Clipping Path.
/// </summary>
[OpenXmlType(typeof(DXVO.ClipPath))]
[DataContract]
[XmlRoot("ClipPath", Namespace = "DocumentModel.Vml")]
public partial class ClipPath: ModelElement<DXVO.ClipPath>
{
  /// <summary>
  ///   Path Definition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ClipPath.Value))]
  public string? Value
  {
    get => GetStringProperty(ref _Value, GetBackstageElement()?.Value);
    set => UpdateStringField(ref _Value, value);
  }

  private string? _Value;
}