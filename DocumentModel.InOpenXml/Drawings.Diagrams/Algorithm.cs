namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Algorithm.
/// </summary>
[OpenXmlType(typeof(DXDD.Algorithm))]
[DataContract]
[XmlRoot("Algorithm", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Algorithm: ModelElement<DXDD.Algorithm>
{
  /// <summary>
  ///   Algorithm Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Algorithm.Type))]
  public AlgorithmType? Type
  {
    get => GetValueProperty<AlgorithmType>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }
  private AlgorithmType? _Type;

  /// <summary>
  ///   Revision Number
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Algorithm.Revision))]
  public UInt32? Revision
  {
    get => GetValueProperty<uint>(ref _Revision, GetBackstageElement()?.Revision);
    set => UpdateField(ref _Revision, value);
  }
  private UInt32? _Revision;

  /// <summary>
  /// Parameters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Parameter))]
  public Parameters? Parameters
  {
    get => GetElement<Parameters, DXDD.Parameter>(ref _Parameters, GetBackstageElement());
    set => UpdateField(ref _Parameters, value);
  }
  private Parameters? _Parameters;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}