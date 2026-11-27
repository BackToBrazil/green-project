using Godot;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle.UI;

public partial class Dialog : State
{
    public Dialog(BattleView view)
    {
        Context = view;
    }

    public override void Enter()
    {
        GD.Print("ENTERING DIALOG");
        if (!Context.TurnDescription.Visible)
            Context.TurnDescription.Call("pop_open");
    }

    public async Task SayLine(string line)
    {
        Context.TurnDescription.Call("say", line);
        await ToSignal(Context.TurnDescription, "advanced");
        //Context.ChangeState(Context.States["Idle"]);
        return;
    }

    public override void Exit()
    {
        GD.Print("EXITING DIALOG\n");
        if (Context.TurnDescription.Visible)
            Context.TurnDescription.Call("pop_close");
    }
}
