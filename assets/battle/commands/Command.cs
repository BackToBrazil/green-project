using Godot;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle;

public abstract partial class Command : RefCounted
{
    public abstract Task<Resolve> Execute(BattleController controller);
}
