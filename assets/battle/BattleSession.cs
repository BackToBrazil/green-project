using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle;

public partial class BattleSession : Node
{
    public Queue Queue { get; private set; } = null;

    public BattleSession()
    {
        Queue = new Queue();
    }
    
    public async Task<Array<BattleParticipant>> Initialize(Array<int> participants)
    {
        return await Queue.BuildQueue(participants);
    }
}
