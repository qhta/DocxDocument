namespace DocumentModel.Drawings;

/// <summary>
///   Represents normal autofit settings for text, including font scaling and line space reduction.
/// </summary>
[OpenXmlType(typeof(DXD.NormalAutoFit))]
[DataContract]
[XmlRoot("NormalAutoFit", Namespace = "DocumentModel.Drawings")]
public partial class NormalAutoFit: ModelElement<DXD.NormalAutoFit>
{
  /// <summary>
  ///   Percentage scale applied to the font size for autofitting text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NormalAutoFit.FontScale))]
  public Int32? FontScale
  {
    get => _FontScale ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.FontScale);
    set => UpdateField(ref _FontScale, value, nameof(FontScale));
  }

  private Int32? _FontScale;

  /// <summary>
  ///   Percentage reduction applied to line spacing for autofitting text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NormalAutoFit.LineSpaceReduction))]
  public Int32? LineSpaceReduction
  {
    get => _LineSpaceReduction ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.LineSpaceReduction);
    set => UpdateField(ref _LineSpaceReduction, value, nameof(LineSpaceReduction));
  }

  private Int32? _LineSpaceReduction;
}