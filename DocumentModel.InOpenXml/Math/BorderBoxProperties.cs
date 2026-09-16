namespace DocumentModel.Math;

/// <summary>
///   This element specifies the properties of the Border Box object, which dictate the types of lines that can be drawn as part of the border. 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.BorderBoxProperties))]
[DataContract]
[XmlRoot("BorderBoxProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(BorderBox))]
public partial class BorderBoxProperties: ModelElement<DXM.BorderBoxProperties>
{
  /// <summary>
  ///   Hide Top Edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.HideTop))]
  public bool? HideTop
  {
    get => GetProperty(ref _HideTop, GetBackstageObject()?.HideTop);
    set => SetProperty(ref _HideTop, value);
  }
  private bool? _HideTop;

  /// <summary>
  ///   Hide Bottom Edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.HideBottom))]
  public bool? HideBottom
  {
    get => GetProperty(ref _HideBottom, GetBackstageObject()?.HideBottom);
    set => SetProperty(ref _HideBottom, value);
  }
  private bool? _HideBottom;

  /// <summary>
  ///   Hide Left Edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.HideLeft))]
  public bool? HideLeft
  {
    get => GetProperty(ref _HideLeft, GetBackstageObject()?.HideLeft);
    set => SetProperty(ref _HideLeft, value);
  }
  private bool? _HideLeft;

  /// <summary>
  ///   Hide Right Edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.HideRight))]
  public bool? HideRight
  {
    get => GetProperty(ref _HideRight, GetBackstageObject()?.HideRight);
    set => SetProperty(ref _HideRight, value);
  }
  private bool? _HideRight;

  /// <summary>
  ///   Border Box Strikethrough Horizontal.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.StrikeHorizontal))]
  public bool? StrikeHorizontal
  {
    get => GetProperty(ref _StrikeHorizontal, GetBackstageObject()?.StrikeHorizontal);
    set => SetProperty(ref _StrikeHorizontal, value);
  }
  private bool? _StrikeHorizontal;

  /// <summary>
  ///   Border Box Strikethrough Vertical.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.StrikeVertical))]
  public bool? StrikeVertical
  {
    get => GetProperty(ref _StrikeVertical, GetBackstageObject()?.StrikeVertical);
    set => SetProperty(ref _StrikeVertical, value);
  }
  private bool? _StrikeVertical;

  /// <summary>
  ///   Border Box Strikethrough Bottom-Left to Top-Right.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.StrikeBottomLeftToTopRight))]
  public bool? StrikeBottomLeftToTopRight
  {
    get => GetProperty(ref _StrikeBottomLeftToTopRight, GetBackstageObject()?.StrikeBottomLeftToTopRight);
    set => SetProperty(ref _StrikeBottomLeftToTopRight, value);
  }
  private bool? _StrikeBottomLeftToTopRight;

  /// <summary>
  ///   Border Box Strikethrough Top-Left to Bottom-Right.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.StrikeTopLeftToBottomRight))]
  public bool? StrikeTopLeftToBottomRight
  {
    get => GetProperty(ref _StrikeTopLeftToBottomRight, GetBackstageObject()?.StrikeTopLeftToBottomRight);
    set => SetProperty(ref _StrikeTopLeftToBottomRight, value);
  }
  private bool? _StrikeTopLeftToBottomRight;

  /// <summary>
  ///   Specifies formatting of border-box object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BorderBoxProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}

