using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle;

public partial class AttackCommand : Command
{
    private BattleParticipant _originator = null;
    private BattleParticipant _target = null;
    private Action _action;

    public AttackCommand(BattleParticipant originator, BattleParticipant target, Action action) 
    {
        _originator = originator;
        _target = target;
        _action = action;
    }

    public override async Task<Resolve> Execute(BattleController controller)
    {
        Array<BattleParticipant> participants = new Array<BattleParticipant>();

        _target.TakeDamage(_action);
        await controller.UI.SayLine(_originator.Name() + " used a " + _action.ToString() + " on " + _target.Name());

        participants.Add(_originator);
        participants.Add(_target);
        return new Resolve(participants);
    }
}
