namespace Game.Levels.Main
{
    public enum SelectionState { None, Selected, Unselected }
    public interface ISelectable
    {
        public void SetState(SelectionState state);
    }
}
