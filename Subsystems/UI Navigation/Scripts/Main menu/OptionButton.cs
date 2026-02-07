using Godot;
using System;

public partial class OptionButton : Node, IFocusable
{
    public void Activate()
    {
        UIManager.InstanceFromId.Push(GetTree().Root.GetNode<OptionsMenuUI>("OptionsMenuUI"));
    }

    public void Focus()
    {
        throw new NotImplementedException();
    }

    public Vector2 GetCenterGlobalPosition()
    {
        throw new NotImplementedException();
    }

    public void Unfocus()
    {
        throw new NotImplementedException();
    }
}
