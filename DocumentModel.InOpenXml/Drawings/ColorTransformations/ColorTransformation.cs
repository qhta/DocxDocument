namespace DocumentModel.Drawings;

/// <summary>
/// Represents a color transformation for drawing elements. This abstract class serves as a base for specific color transformation implementations, providing a common interface and shared functionality for manipulating color properties in drawing elements.
/// </summary>
[JsonDerivedType(typeof(Tint), "Tint")]
[JsonDerivedType(typeof(Shade), "Shade")]
[KnownType(typeof(AlphaModulation))]
[KnownType(typeof(Tint))]
[KnownType(typeof(Shade))]
[KnownType(typeof(Alpha))]
[KnownType(typeof(AlphaOffset))]
[KnownType(typeof(Blue))]
[KnownType(typeof(BlueModulation))]
[KnownType(typeof(BlueOffset))]
[KnownType(typeof(Luminance))]
[KnownType(typeof(LuminanceOffset))]
[KnownType(typeof(LuminanceModulation))]
[KnownType(typeof(Red))]
[KnownType(typeof(RedOffset))]
[KnownType(typeof(RedModulation))]
[KnownType(typeof(Green))]
[KnownType(typeof(GreenOffset))]
[KnownType(typeof(GreenModulation))]
[KnownType(typeof(Saturation))]
[KnownType(typeof(SaturationOffset))]
[KnownType(typeof(SaturationModulation))]
[KnownType(typeof(Hue))]
[KnownType(typeof(HueOffset))]
[KnownType(typeof(HueModulation))]
[KnownType(typeof(Complement))]
[KnownType(typeof(Inverse))]
[KnownType(typeof(InverseGamma))]
[KnownType(typeof(Gamma))]
[KnownType(typeof(Gray))]

public abstract class ColorTransformation : ModelElement, IChildItem, IColorTransformation
{
  /// <summary>
  ///  Gets the specific OpenXml element type associated with this fill formatting instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  protected abstract Type OpenXmlElementType { get; }

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override DX.OpenXmlElement? GetBackstageObject([CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(context) as DX.OpenXmlElement;
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemType = OpenXmlElementType;
      if (openXmlItemType.IsAbstract)
        return null;
      openXmlElement = Activator.CreateInstance(openXmlItemType) as DX.OpenXmlElement;
      base.SetBackstageObject(openXmlElement);
    }
    return openXmlElement;
  }

  /// <summary>
  /// Abstract method to transform a given color based on the specific color transformation logic implemented in derived classes.
  /// </summary>
  /// <param name="color">The color to be transformed.</param>
  /// <returns>The transformed color.</returns>
  public abstract IColor Transform(IColor color);

}

/// <summary>
/// Generic color transformation class that provides type-safe access to the underlying OpenXml element of type T. This class extends the ColorTransformation base class and allows for specific implementations of color transformations while maintaining a consistent interface for interacting with the underlying OpenXml structure.
/// </summary>
/// <typeparam name="T">The type of the underlying OpenXml element.</typeparam>
public abstract class ColorTransformation<T> : ColorTransformation where T : DX.OpenXmlElement
{
  /// <summary>
  /// Gets the specific OpenXml element type associated with this color transformation instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  protected override Type OpenXmlElementType => typeof(T);

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// </summary>
  /// <param name="context">The context in which the backstage object is being retrieved.</param>
  /// <returns>The underlying Open XML element of type T, or null if it cannot be created.</returns>
  public override T? GetBackstageObject([CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(context) as T;
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemType = OpenXmlElementType;
      if (openXmlItemType.IsAbstract)
        return null;
      openXmlElement = Activator.CreateInstance(openXmlItemType) as T;
      base.SetBackstageObject(openXmlElement);
    }
    return openXmlElement;
  }
}