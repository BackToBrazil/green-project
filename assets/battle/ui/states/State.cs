using Godot;
using System;
namespace GreenProject.Battle.UI;

public abstract partial class State : Node
{
    protected BattleView Context = null;

    public abstract void Enter();
    public abstract void WaitInput();
    public abstract void Exit();
}
