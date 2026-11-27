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

    private bool _isBattleGoingOn = false;

    public override void _Ready()
    {
        EventsManager.Instance.BattleStarted += OnBattleStarted;
    }

    public void BattleOver()
    {
        _isBattleGoingOn = false;
    }

    private async void OnBattleStarted(Encounter encounter)
    {
        Session = new BattleSession();
        Array<BattleParticipant> participants = await Session.Initialize(encounter.Instances);
        await UI.Initialize(participants);
        _isBattleGoingOn = true;
        _ = BattleLoop();
    }

    private async Task BattleLoop()
    {
        while (_isBattleGoingOn)
        {
            GD.Print("======================");
            GD.Print("\nSTART TURN\n");
            await UI.SayLine(Session.Queue.Active.Name() + "'s turn");

            Command command = await WaitAction();
            Resolve result = await command.Execute(this);
            await result.Execute(this);
            GD.Print("\nEND TURN\n");
            GD.Print("======================");
            Session.Queue.AdvanceQueue();
        }
        UI.Visible = false;
        Session = null;
        EventsManager.Instance.EmitSignal(EventsManager.SignalName.BattleFinished);
    }

    private async Task<Command> WaitAction()
    {
        if(Session.Queue.Active.Instance.Definition.Type == CharacterDefinition.Controller.PLAYER)
        {
            Task<Command> commandTask = UI.RequestCommand();
            Command command = await commandTask;
            return command;
        }
        else
        {
            DecisionMaker ai = new DecisionMaker(Session.Queue.Active);
            Task<Command> commandTask = ai.RequestCommand(this);
            Command command = await commandTask;
            return command;
        }
    }
}
