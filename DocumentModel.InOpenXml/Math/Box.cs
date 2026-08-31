namespace DocumentModel.Math;

/// <summary>
///   This element specifies the box object, which is used to group components of an equation or other instance of mathematical text. 
///   A boxed object can (for example) serve as an operator emulator with or without an alignment point, 
///   serve as a line break point, have associated argSz, or be grouped such as not to allow line breaks within. 
///   If boxPr is omitted, all properties will be “false” by default.
/// </summary>
[OpenXmlType(typeof(DXM.Box))]
[DataContract]
[XmlRoot("Box", Namespace = "DocumentModel.Math")]
public partial class Box: ModelElement<DXM.Box>, ICommonMathContent
{
  /// <summary>
  ///   Specifies properties of box object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Box.BoxProperties))]
  public BoxProperties? BoxProperties
  {
    get => _BoxProperties ??= (BoxProperties?)GetProperty<BoxProperties?>(GetBackstageElement()?.BoxProperties);
    set => UpdateField(ref _BoxProperties, value, nameof(BoxProperties));
  }

  private BoxProperties? _BoxProperties;

  /// <summary>
  ///   Specifies the argument of box function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Box.Base))]
  public Base? Base
  {
    get => _Base ??= (Base?)GetProperty<Base?>(GetBackstageElement()?.Base);
    set => UpdateField(ref _Base, value, nameof(Base));
  }

  private Base? _Base;
}