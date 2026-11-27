using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
using System.Runtime.CompilerServices;
namespace GreenProject.Battle.UI;

public partial class MemberSelection : State
{
    private Array<BattleParticipant> _party = new Array<BattleParticipant>();

    public MemberSelection(BattleView view)
    {
        Context = view;
        
    }

    public override void Enter()
    {
        Context.SelectedMember = null;

        Array<string> names = new Array<string>();

        foreach(BattleParticipant member in Context.Participants)
        {
            if (member.Instance.Definition.Type == CharacterDefinition.Controller.PLAYER)
            {
                _party.Add(member);
                names.Add(member.Instance.Definition.CharacterName);
            }
        }

        Context.PartyNamesGrid.Call("set_items", names);

        if(!Context.PartyNamesGrid.IsConnected("chosen", Callable.From<int>(OnMemberChosen)))
            Context.PartyNamesGrid.Connect("chosen", Callable.From<int>(OnMemberChosen));
        Context.PartyNamesGrid.Set("active", true);
    }

    public override void Exit()
    {
        //Context.PartyNamesGrid.Disconnect("chosen", Callable.From<int>(OnMemberChosen));
        Context.PartyNamesGrid.Set("active", false);
    }

    private void OnMemberChosen(int index)
    {
        if(index <= _party.Count)
        {
            Context.SelectedMember = _party[index];
            GD.Print(_party[index].Instance.Definition.CharacterName);
            Context.ChangeState(Context.States["ActionSelection"]);
        }
    }
}
