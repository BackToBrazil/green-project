using Godot;
using Godot.Collections;
using System;
namespace GreenProject.Battle;
using GreenProject.Characters;

public interface ISpawner
{
    public Array<CharacterDefinition> GetDefinitions();
    public void SetInstances(Array<int> instances);
}
