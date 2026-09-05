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
    get => GetValueProperty<int>(ref _FontScale, GetBackstageElement()?.FontScale);
    set => UpdateField(ref _FontScale, value);
  }

  private Int32? _FontScale;

  /// <summary>
  ///   Percentage reduction applied to line spacing for autofitting text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NormalAutoFit.LineSpaceReduction))]
  public Int32? LineSpaceReduction
  {
    get => GetValueProperty<int>(ref _LineSpaceReduction, GetBackstageElement()?.LineSpaceReduction);
    set => UpdateField(ref _LineSpaceReduction, value);
  }

  private Int32? _LineSpaceReduction;
}