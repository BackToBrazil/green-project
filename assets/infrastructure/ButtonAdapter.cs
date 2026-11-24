using Godot;
using GreenProject.Characters;
using GreenProject.UI;
using GreenProject.Battle.UI;
using System;
namespace GreenProject.Infrastructure;

public partial class ButtonAdapter : RefCounted
{
    public string EventType {  get; private set; }
    public string ButtonText { get; private set; }
    private Mediator _client;
    private int _index = -1;
    private Button _button = null;

    public ButtonAdapter(Mediator client, string eventType)
    {
        _client = client;
        EventType = eventType;
    }

    public void ConnectButton(GridContainer grid, string buttonText)
    {
        ButtonText = buttonText;

        _button = (Button)grid.Call("add_item", ButtonText);
        _index = (int)grid.Get("index");
        grid.Connect("chosen", new Callable(this, MethodName.OnChosen));
    }

    private void OnChosen(int index)
    {
        if (index == _index)
            _client.Notify(this, "chosen");
    }

}
