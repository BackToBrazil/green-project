using Godot;
using System;
namespace GreenProject.Battle.UI;

public partial class ActionSelection : State
{
    private Callable _chosenCallable = new Callable();
    private Callable _cancelledCallable = new Callable();

    public ActionSelection(BattleView view)
    {
        Context = view;

        _chosenCallable = Callable.From<int>(OnChosen);
        _cancelledCallable = Callable.From(OnCancel);
    }

    public override void Enter()
    {
        Context.ActionsGrid.Call("set_items", Context.Actions);

        if(!Context.ActionsGrid.IsConnected("chosen", _chosenCallable))
            Context.ActionsGrid.Connect("chosen", _chosenCallable);

        if(!Context.ActionsGrid.IsConnected("cancelled", _cancelledCallable))
            Context.ActionsGrid.Connect("cancelled", _cancelledCallable);

        Context.ActionsGrid.GetParent().Call("pop_open");
    }

    private void OnCancel()
    {
        Exit();
        Context.ChangeState(Context.States["MemberSelection"]);
    }

    public override void Exit()
    {
        Context.ActionsGrid.GetParent().Call("pop_close");
    }

    private void OnChosen(int index)
    {
        if(index <= Context.Actions.Count)
        {
            Context.ActionChosen = Context.Actions[index];
            GD.Print(Context.Actions[index]);
            Context.ChangeState(Context.States["OptionSelection"]);
        }
    }
}
