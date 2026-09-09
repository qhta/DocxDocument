namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the LayoutVariablePropertySetType Class.
/// </summary>
[OpenXmlType(typeof(DXDD.LayoutVariablePropertySetType))]
public abstract partial class LayoutVariablePropertySetType<T> : ModelElement<T> where T : DXDD.LayoutVariablePropertySetType
{
  /// <summary>
  ///   Show Organization Chart User class.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.OrganizationChart))]
  public bool? OrganizationChart
  {
    get => GetProperty(ref _OrganizationChart, GetBackstageElement()?.OrganizationChart);
    set => SetProperty(ref _OrganizationChart, value);
  }
  private bool? _OrganizationChart;

  /// <summary>
  ///   Maximum Children.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.MaxNumberOfChildren))]
  public Int32? MaxNumberOfChildren
  {
    get => GetProperty(ref _MaxNumberOfChildren, GetBackstageElement()?.MaxNumberOfChildren);
    set => SetProperty(ref _MaxNumberOfChildren, value);
  }
  private Int32? _MaxNumberOfChildren;

  /// <summary>
  ///   Preferred Number of Children.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.PreferredNumberOfChildren))]
  public Int32? PreferredNumberOfChildren
  {
    get => GetProperty(ref _PreferredNumberOfChildren, GetBackstageElement()?.PreferredNumberOfChildren);
    set => SetProperty(ref _PreferredNumberOfChildren, value);
  }
  private Int32? _PreferredNumberOfChildren;

  /// <summary>
  ///   Show Insert Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.BulletEnabled))]
  public bool? BulletEnabled
  {
    get => GetProperty(ref _BulletEnabled, GetBackstageElement()?.BulletEnabled);
    set => SetProperty(ref _BulletEnabled, value);
  }
  private bool? _BulletEnabled;

  /// <summary>
  ///   Diagram Direction.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.Direction))]
  public Direction? Direction
  {
    get => GetProperty(ref _Direction, GetBackstageElement()?.Direction);
    set => SetProperty(ref _Direction, value);
  }
  private Direction? _Direction;

  /// <summary>
  ///   Organization Chart Branch GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.HierarchyBranch))]
  public HierarchyBranchStyle? HierarchyBranch
  {
    get => GetProperty(ref _HierarchyBranch, GetBackstageElement()?.HierarchyBranch);
    set => SetProperty(ref _HierarchyBranch, value);
  }
  private HierarchyBranchStyle? _HierarchyBranch;

  /// <summary>
  ///   One by One Animation String.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.AnimateOneByOne))]
  public AnimateOneByOne? AnimateOneByOne
  {
    get => GetProperty(ref _AnimateOneByOne, GetBackstageElement()?.AnimateOneByOne);
    set => SetProperty(ref _AnimateOneByOne, value);
  }
  private AnimateOneByOne? _AnimateOneByOne;

  /// <summary>
  ///   Level Animation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.AnimationLevel))]
  public AnimationLevelString? AnimationLevel
  {
    get => GetProperty(ref _AnimationLevel, GetBackstageElement()?.AnimationLevel);
    set => SetProperty(ref _AnimationLevel, value);
  }
  private AnimationLevelString? _AnimationLevel;

  /// <summary>
  ///   Shape Resize GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutVariablePropertySetType.ResizeHandles))]
  public ResizeHandlesString? ResizeHandles
  {
    get => GetProperty(ref _ResizeHandles, GetBackstageElement()?.ResizeHandles);
    set => SetProperty(ref _ResizeHandles, value);
  }
  private ResizeHandlesString? _ResizeHandles;
}

/// <summary>
/// Concrete LayoutVariablePropertySetType class.
/// </summary>
[OpenXmlType(typeof(DXDD.LayoutVariablePropertySetType))]
[DataContract]
[XmlRoot("LayoutVariablePropertySetType", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class LayoutVariablePropertySetType : LayoutVariablePropertySetType<DXDD.LayoutVariablePropertySetType>
{
}