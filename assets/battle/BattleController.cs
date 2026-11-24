using Godot;
using Godot.Collections;
using GreenProject.Characters;
using GreenProject.Battle.UI;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle;

[GlobalClass]
public partial class BattleController : Node
{
    [Export]
    public BattleView UI { get; private set; }

    public BattleSession Session { get; private set; }

    public override void _Ready()
    {
        EventsManager.Instance.BattleStarted += OnBattleStarted;
    }

    private async void OnBattleStarted(Encounter encounter)
    {
        Session = new BattleSession();
        Array<BattleParticipant> participants = await Session.Initialize(encounter.Instances);
        await UI.Initialize(participants);
        BattleLoop();
    }

    private void BattleLoop()
    {

    }
}
