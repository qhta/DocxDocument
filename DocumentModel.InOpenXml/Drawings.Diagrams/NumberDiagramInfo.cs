namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Defines the NumberDiagramInfo Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.DiagramAutoBullet</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO19DD1.NumberDiagramInfo))]
[DataContract]
[XmlRoot("NumberDiagramInfo", Namespace = "DocumentModel.Drawings.Diagram1")]
[ChildOf(typeof(NumberDiagramInfoList))]
public partial class NumberDiagramInfo: ModelElement<DXO19DD1.NumberDiagramInfo>
{
  /// <summary>
  ///   lvl
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.NumberDiagramInfo.Lvl))]
  public UInt32? Lvl
  {
    get => GetProperty<uint>(ref _Lvl, GetBackstageObject()?.Lvl);
    set => SetProperty(ref _Lvl, value);
  }
  private UInt32? _Lvl;

  /// <summary>
  ///   ptType
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.NumberDiagramInfo.PtType))]
  public StorageType? PtType
  {
    get => GetProperty<StorageType>(ref _PtType, GetBackstageObject()?.PtType);
    set => SetProperty(ref _PtType, value);
  }
  private StorageType? _PtType;

  /// <summary>
  ///   DiagramAutoBullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.NumberDiagramInfo.DiagramAutoBullet))]
  public DiagramAutoBullet? DiagramAutoBullet
  {
    get => GetProperty<DiagramAutoBullet>(ref _DiagramAutoBullet, GetBackstageObject()?.DiagramAutoBullet);
    set => SetProperty(ref _DiagramAutoBullet, value);
  }
  private DiagramAutoBullet? _DiagramAutoBullet;
}
