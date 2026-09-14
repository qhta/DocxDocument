namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the height of the current table row within the current table.
/// This height is used to determine the resulting height of the table row, which can be absolute or relative depending on its attribute values.
/// </summary>
[OpenXmlType(typeof(DXW.TableRowHeight))]
[DataContract]
[XmlRoot("TableRowHeight", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableRowProperties<>))]
public partial class TableRowHeight : ModelElement<DXW.TableRowHeight>
{
 /// <summary>
 /// Table row height value, specifying the height in twips.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXW.TableRowHeight.Val))]
 public Twips? Value
 {
   get => GetProperty(ref _Value, GetBackstageObject()?.Val);
   set => SetProperty(ref _Value, value);
 }
 private Twips? _Value;

 /// <summary>
 /// Table row height type, specifying whether the height is at least, exactly, or auto.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXW.TableRowHeight.HeightType))]
 public HeightMeasureType? Type
 {
   get => GetProperty(ref _Type, GetBackstageObject()?.HeightType);
   set => SetProperty(ref _Type, value);
 }
 private HeightMeasureType? _Type;
}