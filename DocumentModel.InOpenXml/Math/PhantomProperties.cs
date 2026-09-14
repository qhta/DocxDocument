namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties of the Phantom object, 
///   including whether the phantom is hidden or visible 
///   and the amount of space that is considered when laying out text and objects around phantoms.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.PhantomProperties))]
[DataContract]
[XmlRoot("PhantomProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Phantom))]
public partial class PhantomProperties: ModelElement<DXM.PhantomProperties>
{
  /// <summary>
  ///   Specifies the show property of the phantom phant. When 0 or false, the phant base e is hidden. 
  ///   If this element is omitted, the base e is shown. 
  ///   Whether the element is absent or present without the val attribute, 
  ///   the default of the val attribute is 1 meaning that this property is applied.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PhantomProperties.ShowPhantom))]
  public bool? ShowPhantom
  {
    get => GetProperty<bool>(ref _ShowPhantom, GetBackstageObject()?.ShowPhantom);
    set => SetProperty(ref _ShowPhantom, value);
  }
  private bool? _ShowPhantom;

  /// <summary>
  ///   This element specifies that the phantom has zero width. 
  ///   The width of the contents of the phantom is not considered during layout. 
  ///   When this property is omitted, the phantom does have width (zero width is not applied).
  ///   When the element is absent, the default value of the property is 0 meaning that this property is not applied.
  ///   When the element is present and the val attribute is absent, 
  ///   the default of the val attribute is 1 meaning that this property is applied.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PhantomProperties.ZeroWidth))]
  public bool? ZeroWidth
  {
    get => GetProperty<bool>(ref _ZeroWidth, GetBackstageObject()?.ZeroWidth);
    set => SetProperty(ref _ZeroWidth, value);
  }
  private bool? _ZeroWidth;

  /// <summary>
  ///   This element specifies that the phantom has zero ascent. 
  ///   The ascent of the contents of the phantom is not considered during layout. 
  ///   When this property is omitted, the phantom does have ascent (zero ascent is not applied).
  ///   When the element is absent, the default value of the property is 0 meaning that this property is not applied.
  ///   When the element is present and the val attribute is absent, 
  ///   the default of the val attribute is 1 meaning that this property is applied.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PhantomProperties.ZeroAscent))]
  public bool? ZeroAscent
  {
    get => GetProperty<bool>(ref _ZeroAscent, GetBackstageObject()?.ZeroAscent);
    set => SetProperty(ref _ZeroAscent, value);
  }
  private bool? _ZeroAscent;

  /// <summary>
  ///   This element specifies that the phantom has zero descent. 
  ///   The descent of the contents of the phantom is not considered during layout. 
  ///   When this property is omitted, the phantom does have descent (zero descent is not applied).
  ///   When the element is absent, the default value of the property is 0 meaning that this property is not applied.
  ///   When the element is present and the val attribute is absent, 
  ///   the default of the val attribute is 1 meaning that this property is applied.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PhantomProperties.ZeroDescent))]
  public bool? ZeroDescent
  {
    get => GetProperty<bool>(ref _ZeroDescent, GetBackstageObject()?.ZeroDescent);
    set => SetProperty(ref _ZeroDescent, value);
  }
  private bool? _ZeroDescent;

  /// <summary>
  ///   This element specifies that the phantom is transparent for spacing. 
  ///   This means that if the contents of the phantom are belonging to a special spacing interface 
  ///   (such as binary operators, relational operators, differentials, etc.), 
  ///   the contents of that phantom are taken into consideration when laying out text. 
  ///   If transparency is turned off, then the contents of the phantom are ignored during layout. 
  ///   When this element is omitted, transparency is 0 or false. In other words, when the element is absent, 
  ///   the default value of the property is 0 meaning that this property is not applied.
  ///   When the element is present and the val attribute is absent, 
  ///   the default of the val attribute is 1 meaning that this property is applied.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PhantomProperties.Transparent))]
  public bool? Transparent
  {
    get => GetProperty<bool>(ref _Transparent, GetBackstageObject()?.Transparent);
    set => SetProperty(ref _Transparent, value);
  }
  private bool? _Transparent;

  /// <summary>
  ///   Specifies formatting of phantom object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PhantomProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
