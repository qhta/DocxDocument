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
    get => _Type ??= (AlgorithmType?)GetProperty<AlgorithmType?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }
  private AlgorithmType? _Type;

  /// <summary>
  ///   Revision Number
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Algorithm.Revision))]
  public UInt32? Revision
  {
    get => _Revision ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Revision);
    set => UpdateField(ref _Revision, value, nameof(Revision));
  }
  private UInt32? _Revision;

  /// <summary>
  /// Parameters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Parameter))]
  public Parameters? Parameters
  {
    get => _Parameters ??= GetElement<Parameters, DXDD.Parameter>(GetBackstageElement());
    set => UpdateField(ref _Parameters, value, nameof(Parameters));
  }
  private Parameters? _Parameters;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= GetElement<IExtensionList, DXDD.ExtensionList>(GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }
  private IExtensionList? _ExtensionList;
}