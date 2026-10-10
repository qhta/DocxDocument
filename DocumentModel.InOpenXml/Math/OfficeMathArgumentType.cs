namespace DocumentModel.Math;
/// <summary>
///   Represents an argument type for Office Math elements, providing a model wrapper for OpenXml math argument types.
/// </summary>
/// <typeparam name = "OpenXmlType">The OpenXml math argument type being wrapped.</typeparam>
[OpenXmlType(typeof(DXM.OfficeMathArgumentType))]
[ContentProperty(nameof(Items))]
public abstract class OfficeMathArgumentType<OpenXmlType> : ModelElementWithItems<OpenXmlType>
 where OpenXmlType : DXM.OfficeMathArgumentType
{
  /// <summary>
  ///  Specifies the properties of the argument, such as its alignment and spacing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Base.ArgumentProperties))]
  public ArgumentProperties? ArgumentProperties
  {
    get => GetProperty(ref _ArgumentProperties);
    set => SetProperty(ref _ArgumentProperties, value);
  }
  private ArgumentProperties? _ArgumentProperties;

}