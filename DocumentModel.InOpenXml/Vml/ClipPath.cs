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
    get => _Value ??= (string?)GetProperty<string?>(GetBackstageElement()?.Value);
    set => UpdateField(ref _Value, value, nameof(Value));
  }

  private string? _Value;
}