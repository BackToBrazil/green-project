using Godot;
using GreenProject.Characters;
using System;
namespace GreenProject.Battle;

public partial class PhysicalAttackAction : Action
{
    private BattleParticipant _participant;
    private float _damage = 10f;

    public PhysicalAttackAction(BattleParticipant participant)
    {
        _participant = participant;
    }

    public override void Execute()
    {
        
    }

    public override float Damage()
    {
        GD.Print("Physical Attack Action Damage: " + _damage + "\n");
        return _damage;
    }
}
