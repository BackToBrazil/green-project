using Godot;
using System;
namespace GreenProject.Characters;

public partial class BattleParticipant : RefCounted
{
    public CharacterInstance Instance {  get; private set; }

}
