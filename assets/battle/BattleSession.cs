using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle;

public partial class BattleSession : Node
{
    private Queue _queue;

    public BattleSession()
    {
        _queue = new Queue();
    }
    
    public async Task<Array<BattleParticipant>> Initialize(Array<int> participants)
    {
        return await _queue.BuildQueue(participants);
    }
}
