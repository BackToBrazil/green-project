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

    private BattleSession _session;
    private Array<int> _instances;

    public override void _EnterTree()
    {
        AddToGroup("spawner");
    }

    public void OnBattleStart()
    {
        _session = new BattleSession();
        EventsManager.Instance.EmitSignal(EventsManager.SignalName.BattleStarted, _session);
    }

    public Array<CharacterDefinition> GetDefinitions()
    {
        return Participants;
    }

    public void SetInstances(Array<int> ids)
    {
        _instances = ids;
        foreach (int id in _instances)
        {
            GD.Print(id);
        }
        GD.Print('\n');
    }
}
