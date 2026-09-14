namespace DocumentModel.Drawings;

/// <summary>
///   Represents a stop in a custom dash pattern, defining the length of a dash and the following space.
/// </summary>
[OpenXmlType(typeof(DXD.DashStop))]
[DataContract]
[XmlRoot("DashStop", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(CustomDash))]
public partial class DashStop: ModelElement<DXD.DashStop>
{
  /// <summary>
  ///   Length of the dash segment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DashStop.DashLength))]
  public Int32? DashLength
  {
    get => GetProperty<int>(ref _DashLength, GetBackstageObject()?.DashLength);
    set => SetProperty(ref _DashLength, value);
  }
  private Int32? _DashLength;

  /// <summary>
  ///   Length of the space segment following the dash.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.DashStop.SpaceLength))]
  public Int32? SpaceLength
  {
    get => GetProperty<int>(ref _SpaceLength, GetBackstageObject()?.SpaceLength);
    set => SetProperty(ref _SpaceLength, value);
  }
  private Int32? _SpaceLength;
}