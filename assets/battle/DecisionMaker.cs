using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
using System.Threading.Tasks;
using static GreenProject.Characters.CharacterDefinition;
namespace GreenProject.Battle;

public class DecisionMaker
{
    private Array<Action> _actions = new Array<Action>();
    private BattleParticipant _battleParticipant = null;

    public DecisionMaker(BattleParticipant participant) 
    {
        _battleParticipant = participant;
        _actions.Add(new PhysicalAttackAction(participant));
    }


    public async Task<Command> RequestCommand(BattleController controller)
    {
        BattleParticipant target = GetRandomTarget(controller);

        return new AttackCommand(_battleParticipant, target, GetActionChoice());
    }

    private BattleParticipant GetRandomTarget(BattleController controller)
    {
        int randomIndex = Random.Shared.Next(_actions.Count);

        Array<BattleParticipant> targets = controller.Session.Queue.GetParticipantsOfType(CharacterDefinition.Controller.PLAYER);
        return targets[randomIndex];
    }

    private Action GetActionChoice()
    {
        int randomIndex = Random.Shared.Next(_actions.Count);
        return _actions[randomIndex];
    }
}
