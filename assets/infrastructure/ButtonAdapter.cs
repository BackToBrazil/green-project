using Godot;
using GreenProject.Characters;
using GreenProject.UI;
using GreenProject.Battle.UI;
using System;
using System.Reflection.Metadata.Ecma335;
namespace GreenProject.Infrastructure;

public partial class ButtonAdapter : Button
{
    [Signal]
    public delegate void OnChosenEventHandler(BattleParticipant character);

    public BattleParticipant Character { get; private set; } = null;

    public ButtonAdapter(BattleParticipant participant)
    {
        Character = participant;
    }

    public override void _Ready()
    {
        Pressed += () => { EmitSignal(SignalName.OnChosen, Character); };
    }
}
