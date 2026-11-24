using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
namespace GreenProject.Battle.UI;

public partial class MemberSelection : State
{
    private Dictionary<int, string> _partyIndex = new Dictionary<int, string>();

    public MemberSelection(BattleView view)
    {
        Context = view;
    }

    public override void Enter()
    {
        Array<string> party = new Array<string>();

        foreach(BattleParticipant member in Context.Participants)
        {
            if(member.Instance.Definition.Type == CharacterDefinition.Controller.PLAYER)
            {
                party.Add(member.Instance.Definition.CharacterName);
                _partyIndex.Add((int)Context.PartyNamesGrid.Get("index"), member.Instance.Definition.CharacterName);
            }
        }

        Context.PartyNamesGrid.Connect("chosen", new Callable(this, MethodName.OnMemberChosen));
        Context.PartyNamesGrid.Call("set_items", party);

        Context.PartyNamesGrid.Set("active", true);

        WaitInput();
    }

    public override void Exit()
    {
        Context.PartyNamesGrid.Disconnect("chosen", new Callable(this, MethodName.OnMemberChosen));
        Context.PartyNamesGrid.Set("active", false);
    }

    public override void WaitInput()
    {
        
    }

    private void OnMemberChosen(int index)
    {
        
        if (_partyIndex.ContainsKey(index))
        {
            
            GD.Print("MEMBER " +  _partyIndex[index] + " CHOSEN!");
        }
    }
}
