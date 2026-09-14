namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Algorithm.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Parameter</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.Algorithm))]
[DataContract]
[XmlRoot("Algorithm", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramChooseElse))]
[ChildOf(typeof(DiagramChooseIf))]
[ChildOf(typeof(ForEach))]
[ChildOf(typeof(LayoutNode))]
public partial class Algorithm: ModelElement<DXDD.Algorithm>
{
  /// <summary>
  ///   Algorithm Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Algorithm.Type))]
  public AlgorithmType? Type
  {
    get => GetProperty<AlgorithmType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private AlgorithmType? _Type;

  /// <summary>
  ///   Revision Number
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Algorithm.Revision))]
  public UInt32? Revision
  {
    get => GetProperty<uint>(ref _Revision, GetBackstageObject()?.Revision);
    set => SetProperty(ref _Revision, value);
  }
  private UInt32? _Revision;

  /// <summary>
  /// Parameters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Parameter))]
  public Parameters? Parameters
  {
    get => GetElement<Parameters, DXDD.Parameter>(ref _Parameters, GetBackstageObject());
    set => SetProperty(ref _Parameters, value);
  }
  private Parameters? _Parameters;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
