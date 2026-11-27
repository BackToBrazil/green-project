using Godot;
using Godot.Collections;
using System;
namespace GreenProject.Battle.UI;

public partial class OptionSelection : State
{
    private Array<string> _options = new Array<string>();

    public OptionSelection(BattleView view) 
    {
        Context = view;
    }

    public override void Enter()
    {
        if (!Context.OptionsGrid.IsConnected("chosen", Callable.From<int>(OnChosen)))
            Context.OptionsGrid.Connect("chosen", Callable.From<int>(OnChosen));
        if (!Context.OptionsGrid.IsConnected("cancelled", Callable.From(OnCancel)))
            Context.OptionsGrid.Connect("cancelled", Callable.From(OnCancel));


        if (Context.ActionChosen == "attacks")
        {
            _options = Context.SelectedMember.Instance.Definition.Attacks;
            Context.OptionsGrid.Call("set_items", _options);
        }
        else if (Context.ActionChosen == "spells")
        {
            _options = Context.SelectedMember.Instance.Definition.Spells;
            Context.OptionsGrid.Call("set_items", _options);
        }
        else if (Context.ActionChosen == "items")
        {
            _options = Context.SelectedMember.Instance.Definition.Items;
            Context.OptionsGrid.Call("set_items", _options);
        }
        else if(Context.ActionChosen == "flee")
        {
            GD.Print("FLEE");
            OnCancel();
            return;
        }

        Context.OptionsGrid.GetParent().Call("pop_open");
    }

    private void OnCancel()
    {
        Context.ChangeState(Context.States["MemberSelection"]);
    }

    private void OnChosen(int index)
    {
        Context.OptionChosen = _options[index];
        GD.Print(_options[index]);
        Context.ChangeState(Context.States["TargetSelection"]);
    }

    public override void Exit()
    {
        Context.ActionChosen = null;
        Context.OptionsGrid.GetParent().Call("pop_close");
    }
}
