using Godot;
using System;
namespace GreenProject.Battle.UI;

public abstract partial class StateController : Control
{
    protected State State { get; set; } = null;

    public virtual void SetInitialState(State state)
    {
        State = state;
        State.Enter();
    }

    public virtual void ChangeState(State new_state)
    {
        if(State != null)
        {
            State.Exit();
        }
        State = new_state;
        State.Enter();
    }
}
