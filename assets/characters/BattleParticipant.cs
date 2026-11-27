using Godot;
using GreenProject.Battle;
using System;
namespace GreenProject.Characters;

public partial class BattleParticipant : RefCounted
{
    public CharacterInstance Instance {  get; private set; }

    public float HP { get; private set; }
    public bool IsAlive {  get; private set; } = true;

    public BattleParticipant(CharacterInstance instance)
    {
        Instance = instance;
        HP = instance.CurrentHP;
    }

    public string Name()
    {
        return Instance.Definition.CharacterName;
    }

    public CharacterDefinition.Controller ControlType()
    {
        return Instance.Definition.Type;
    }

    public void TakeDamage(Battle.Action action)
    {
        GD.Print(Name() + "\nHP: " + HP + "\n");

        float temp = HP - action.Damage();

        HP = Mathf.Max(temp, 0f);

        if(HP <= 0.001f)
            IsAlive = false;
        
        GD.Print(Name() + "\nHP: " + HP + "\n");

        if(!IsAlive)
            GD.Print(Name() + " has died\n");
    }
}
