using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
using System.Runtime.Serialization;
using System.Threading.Tasks;
namespace GreenProject.Battle.UI;

public partial class Initialization : State
{
    public Initialization(BattleView view) 
    {
        Context = view;
    }

    public override void Enter()
    {
        UIBuilder builder = new UIBuilder(Context);
        foreach(BattleParticipant participant in Context.Participants)
        {
            _ = builder.BuildParticipantDisplay(participant);
        }
        DisplayUI();
    }

    public override void Exit()
    {
        
    }

    private void DisplayUI()
    {
        Context.Visible = true;

        foreach (PanelContainer panel in Context.Bottom.GetChildren())
            panel.Call("pop_open");

        Context.EnemiesSprites.Visible = true;

        Context.PartySprites.Visible = true;

        Context.PartyNamesGrid.Set("idle_cursor", false);
        Context.PartyNamesGrid.Set("active", false);

        Context.ChangeState(Context.States["Idle"]);
    }
}
