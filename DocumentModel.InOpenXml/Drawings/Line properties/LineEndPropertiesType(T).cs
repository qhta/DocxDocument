namespace DocumentModel.Drawings;
/// <summary>
///   Represents properties for the line end, including type, width, and length of the line head or end.
/// </summary>
[OpenXmlType(typeof(DXD.LineEndPropertiesType))]
public abstract partial class LineEndPropertiesType<T> : ModelElement<T> where T: DXD.LineEndPropertiesType
{
 /// <summary>
 ///   Type of the line head or end.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.LineEndPropertiesType.Type))]
 public LineEndType? Type
 {
   get => GetProperty(ref _Type);
   set => SetProperty(ref _Type, value);
 }
 private LineEndType? _Type;

 /// <summary>
 ///   Width of the line head or end.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.LineEndPropertiesType.Width))]
 public LineEndWidth? Width
 {
   get => GetProperty(ref _Width);
   set => SetProperty(ref _Width, value);
 }
 private LineEndWidth? _Width;

 /// <summary>
 ///   Length of the line head or end.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.LineEndPropertiesType.Length))]
 public LineEndLength? Length
 {
   get => GetProperty(ref _Length);
   set => SetProperty(ref _Length, value);
 }
 private LineEndLength? _Length;
}