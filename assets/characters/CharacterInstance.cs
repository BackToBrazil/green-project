using Godot;
using System;
namespace GreenProject.Characters;

public partial class CharacterInstance : RefCounted
{
    public CharacterDefinition Definition {  get; private set; }
    public int ID {  get; private set; }
    public float CurrentHP {  get; private set; }
    public float CurrentMP {  get; private set; }

    public CharacterInstance(CharacterDefinition definition, int id)
    {
        Definition = definition;
        ID = id;
        CurrentHP = Definition.BaseHP;
        CurrentMP = Definition.BaseMP;
    }
}
