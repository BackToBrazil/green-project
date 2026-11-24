using Godot;
using System;
namespace GreenProject.Battle;

public abstract partial class Command : RefCounted
{
    public abstract void Execute();
}
