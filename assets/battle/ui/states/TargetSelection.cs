using Godot;
using Godot.Collections;
using GreenProject.Characters;
using GreenProject.Infrastructure;
using System;
namespace GreenProject.Battle.UI;

public partial class TargetSelection : State
{
    [Signal]
    public delegate void TargetSelectedEventHandler();

    public TargetSelection(BattleView view) 
    {
        Context = view;
    }

    public override void Enter()
    {
        Context.SelectedTarget = null;

        Array<ButtonAdapter> targets = new Array<ButtonAdapter>();
        foreach(Node node in Context.EnemiesSprites.GetChildren())
        {
            if(node is ButtonAdapter target)
            {
                if(!target.IsConnected(ButtonAdapter.SignalName.OnChosen, Callable.From<BattleParticipant>(OnChosen)))
                    target.Connect(ButtonAdapter.SignalName.OnChosen, Callable.From<BattleParticipant>(OnChosen));
            }
        }

        Context.EnemiesSprites.GrabFocus();
        Context.TurnDescription.Call("say", "Chose a Target");
        Context.TurnDescription.Call("pop_open");


    }

    public override void Exit()
    {
        Context.EnemiesSprites.ReleaseFocus();
        //Context.TurnDescription.Call("pop_close");
        EmitSignal(SignalName.TargetSelected);
    }

    private void OnCancel()
    {
        Context.ChangeState(Context.States["MemberSelection"]);
    }

    private void OnChosen(BattleParticipant participant)
    {
        //GD.Print(participant.Instance.Definition.CharacterName + " " + participant.Instance.ID);
        Context.SelectedTarget = participant;
        Context.ChangeState(Context.States["Idle"]);
    }
}
