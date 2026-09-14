namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the properties of a drop-down list form field in a WordprocessingML document.
/// This class provides properties for the selected item, default item index, and the collection of list entries, enabling advanced configuration and management of interactive drop-down lists within forms and documents.
/// </summary>
[OpenXmlType(typeof(DXW.DropDownListFormField))]
[DataContract]
[XmlRoot("DropDownListFormField", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(FormFieldData))]
public partial class DropDownListFormField : ModelElement<DXW.DropDownListFormField>
{
  /// <summary>
  /// Index of the currently selected item in the drop-down list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DropDownListFormField.DropDownListSelection))]
  public Int32? DropDownListSelection
  {
    get => GetProperty<int>(ref _DropDownListSelection, GetBackstageObject()?.DropDownListSelection);
    set => SetProperty(ref _DropDownListSelection, value);
  }
  private Int32? _DropDownListSelection;

  /// <summary>
  /// Index of the default item to be selected when the form is loaded.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DropDownListFormField.DefaultDropDownListItemIndex))]
  public Int32? DefaultDropDownListItemIndex
  {
    get => GetProperty<int>(ref _DefaultDropDownListItemIndex, GetBackstageObject()?.DefaultDropDownListItemIndex);
    set => SetProperty(ref _DefaultDropDownListItemIndex, value);
  }
  private Int32? _DefaultDropDownListItemIndex;

  /// <summary>
  /// Collection of list entry form fields representing the available options in the drop-down list.
  /// </summary>
  public ListEntryFormFields ListEntryFormFields
  { get => _ListEntryFormFields ??= new ListEntryFormFields(this, GetBackstageObject()); }
  private ListEntryFormFields? _ListEntryFormFields;
}