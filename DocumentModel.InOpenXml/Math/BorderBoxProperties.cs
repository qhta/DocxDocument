namespace DocumentModel.Math;

/// <summary>
///   This element specifies the properties of the Border Box object, which dictate the types of lines that can be drawn as part of the border. 
/// </summary>
[OpenXmlType(typeof(DXM.BorderBoxProperties))]
[DataContract]
[XmlRoot("BorderBoxProperties", Namespace = "DocumentModel.Math")]
public partial class BorderBoxProperties: ModelElement<DXM.BorderBoxProperties>
{
  /// <summary>
  ///   Hide Top Edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.HideTop))]
  public bool? HideTop
  {
    get => _HideTop ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.HideTop);
    set => UpdateField(ref _HideTop, value, nameof(HideTop));
  }

  private bool? _HideTop;

  /// <summary>
  ///   Hide Bottom Edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.HideBottom))]
  public bool? HideBottom
  {
    get => _HideBottom ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.HideBottom);
    set => UpdateField(ref _HideBottom, value, nameof(HideBottom));
  }

  private bool? _HideBottom;

  /// <summary>
  ///   Hide Left Edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.HideLeft))]
  public bool? HideLeft
  {
    get => _HideLeft ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.HideLeft);
    set => UpdateField(ref _HideLeft, value, nameof(HideLeft));
  }

  private bool? _HideLeft;

  /// <summary>
  ///   Hide Right Edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.HideRight))]
  public bool? HideRight
  {
    get => _HideRight ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.HideRight);
    set => UpdateField(ref _HideRight, value, nameof(HideRight));
  }

  private bool? _HideRight;

  /// <summary>
  ///   Border Box Strikethrough Horizontal.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.StrikeHorizontal))]
  public bool? StrikeHorizontal
  {
    get => _StrikeHorizontal ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.StrikeHorizontal);
    set => UpdateField(ref _StrikeHorizontal, value, nameof(StrikeHorizontal));
  }

  private bool? _StrikeHorizontal;

  /// <summary>
  ///   Border Box Strikethrough Vertical.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.StrikeVertical))]
  public bool? StrikeVertical
  {
    get => _StrikeVertical ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.StrikeVertical);
    set => UpdateField(ref _StrikeVertical, value, nameof(StrikeVertical));
  }

  private bool? _StrikeVertical;

  /// <summary>
  ///   Border Box Strikethrough Bottom-Left to Top-Right.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.StrikeBottomLeftToTopRight))]
  public bool? StrikeBottomLeftToTopRight
  {
    get => _StrikeBottomLeftToTopRight ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.StrikeBottomLeftToTopRight);
    set => UpdateField(ref _StrikeBottomLeftToTopRight, value, nameof(StrikeBottomLeftToTopRight));
  }

  private bool? _StrikeBottomLeftToTopRight;

  /// <summary>
  ///   Border Box Strikethrough Top-Left to Bottom-Right.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.StrikeTopLeftToBottomRight))]
  public bool? StrikeTopLeftToBottomRight
  {
    get => _StrikeTopLeftToBottomRight ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.StrikeTopLeftToBottomRight);
    set => UpdateField(ref _StrikeTopLeftToBottomRight, value, nameof(StrikeTopLeftToBottomRight));
  }

  private bool? _StrikeTopLeftToBottomRight;

  /// <summary>
  ///   Specifies formatting of border-box object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= (ControlProperties?)GetProperty<ControlProperties?>(GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }

  private ControlProperties? _ControlProperties;
}