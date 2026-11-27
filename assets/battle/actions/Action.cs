using Godot;
using System;
namespace GreenProject.Battle;

public abstract partial class Action : RefCounted
{
    public abstract void Execute();
    public abstract float Damage();
}
