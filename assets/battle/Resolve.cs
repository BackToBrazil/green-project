using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle;

public partial class Resolve : RefCounted
{
    private Array<BattleParticipant> _participants = new Array<BattleParticipant>();

    public Resolve(Array<BattleParticipant> participants)
    {
        _participants = participants;
    }

    public async Task Execute(BattleController controller)
    {
        foreach (BattleParticipant participant in _participants)
        {
            if (!participant.IsAlive)
            {
                controller.UI.RemoveSprite(participant);
                controller.Session.Queue.RemoveFromQueue(participant);
            }
        }

        if(controller.Session.Queue.GetParticipantsOfType(CharacterDefinition.Controller.AI).Count <= 0)
        {
            controller.BattleOver();
        }
        else if (controller.Session.Queue.GetParticipantsOfType(CharacterDefinition.Controller.PLAYER).Count <= 0)
        {
            controller.BattleOver();
        }
        else
            return;
    }
}
