namespace DocumentModel;
/// <summary>
/// Interface fo model elements that are child items of a parent object.
/// </summary>
public interface IChildItem<TParent>: IChildItem where TParent : class
{
  ///// <summary>
  ///// Parent element that contains this item.
  ///// </summary>
  //public new TParent? Parent { get; }

  ///// <summary>
  ///// Sets the parent element that contains this item.
  ///// </summary>
  ///// <param name="parent">The parent element.</param>
  //public void SetParent(TParent? parent);
}
