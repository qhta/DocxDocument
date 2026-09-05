using DocumentModel.Drawings.Diagrams;

namespace DocumentModel.Drawings.Diagram1;

/// <summary>
///   Defines the NumberDiagramInfo Class.
/// </summary>
[OpenXmlType(typeof(DXO19DD1.NumberDiagramInfo))]
[DataContract]
[XmlRoot("NumberDiagramInfo", Namespace = "DocumentModel.Drawings.Diagram1")]
public partial class NumberDiagramInfo: ModelElement<DXO19DD1.NumberDiagramInfo>
{
  /// <summary>
  ///   lvl
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.NumberDiagramInfo.Lvl))]
  public UInt32? Lvl
  {
    get => GetValueProperty<uint>(ref _Lvl, GetBackstageElement()?.Lvl);
    set => UpdateField(ref _Lvl, value);
  }

  private UInt32? _Lvl;

  /// <summary>
  ///   ptType
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.NumberDiagramInfo.PtType))]
  public StorageType? PtType
  {
    get => GetValueProperty<StorageType>(ref _PtType, GetBackstageElement()?.PtType);
    set => UpdateField(ref _PtType, value);
  }

  private StorageType? _PtType;

  /// <summary>
  ///   DiagramAutoBullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.NumberDiagramInfo.DiagramAutoBullet))]
  public DiagramAutoBullet? DiagramAutoBullet
  {
    get => GetProperty<DiagramAutoBullet>(ref _DiagramAutoBullet, GetBackstageElement()?.DiagramAutoBullet);
    set => UpdateField(ref _DiagramAutoBullet, value);
  }

  private DiagramAutoBullet? _DiagramAutoBullet;
}