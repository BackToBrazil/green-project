using Godot;
using System;
namespace GreenProject.Battle.UI;

public partial class Idle : State
{
    public Idle(BattleView view) 
    {
        Context = view;
    }

    public override void Enter()
    {
        //if (Context.TurnDescription.Visible == false)
        //    Context.TurnDescription.Call("pop_open");
        //Context.TurnDescription.Call("say", "", "");
    }

    public override void Exit()
    {
        //Context.TurnDescription.Call("pop_close");
    }

    private void OnAdvanced()
    {

    }
}
