using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
namespace GreenProject.Battle;

[GlobalClass]
public partial class Encounter : Marker2D, ISpawner
{
    [Export(PropertyHint.File, "*.tres")]
    public Array<CharacterDefinition> Participants { get; private set; }
    public Array<int> Instances {  get; private set; }

    public override void _EnterTree()
    {
        AddToGroup("spawner");
    }
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_up") && !GameState.Instance.IsDialogBoxOpen && !GameState.Instance.IsBattleHappening)
        {
            EventsManager.Instance.EmitSignal(EventsManager.SignalName.BattleStarted, this);
        }
    }

    public Array<CharacterDefinition> GetDefinitions()
    {
        return Participants;
    }

    public void SetInstances(Array<int> ids)
    {
        Instances = ids;
        //foreach (int id in Instances)
        //{
        //    GD.Print(id);
        //}
        //GD.Print('\n');
    }
}
