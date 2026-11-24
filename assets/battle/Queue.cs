using Godot;
using Godot.Collections;
using System;
using GreenProject.Characters;
using System.Threading.Tasks;
namespace GreenProject.Battle;

public partial class Queue : Node
{
    public Array<BattleParticipant> Participants { get; private set; } = new Array<BattleParticipant>();
    public BattleParticipant Active = null;

    public async Task<Array<BattleParticipant>> BuildQueue(Array<int> participants)
    {
        BattleParticipant player = new BattleParticipant(GameSession.Instance.PlayerInstance);
        Participants.Add(player);
        Active = player;

        for (int i = 0; i < participants.Count; i++)
        {
            CharacterInstance inst = GameSession.Instance.FindCharacter(participants[i]);
            BattleParticipant participant;
            if (inst != null)
            {
                participant = new BattleParticipant(inst);
                Participants.Add(participant);
            }
        }
        PrintQueue();
        return Participants;
    }


    private void PrintQueue()
    {
        GD.Print("===Queue Created===\n");
        foreach (BattleParticipant item in Participants)
        {
            GD.Print(string.Format("Participant Name: {0}\nID: {1}", item.Instance.Definition.CharacterName, item.Instance.ID));
            GD.Print('\n');
        }
    }
}
