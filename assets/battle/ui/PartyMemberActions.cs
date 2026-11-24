using Godot;
using GreenProject.Characters;
using GreenProject.Infrastructure;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle.UI;

public partial class PartyMemberActions : Node
{
    public string CharacterName { get; private set; }

    private ButtonAdapter _button = null;
    private BattleView _client = null;
    public PartyMemberActions(BattleView client) 
    {
        _client = client;
    }

    public async Task CreateMemberActions(CharacterInstance character)
    {
        CharacterName = character.Definition.CharacterName;

        ButtonAdapter b = new ButtonAdapter(_client, "actions");
        b.ConnectButton(_client.PartyNamesGrid, CharacterName);
        _button = b;
    }

    public void OpenActionsWindow()
    {
        _client.PartyNamesGrid.Set("active", false);

        
        _client.ActionsGrid.Connect("chosen", new Callable(this, MethodName.OnChosen));

        _client.ActionsGrid.GetParent().Call("pop_open");
    }

    private void OnChosen(int index)
    {
        switch (index)
        {
            case 0:
                GD.Print(0);
                break;
            case 1:
                GD.Print(1);
                break;
            case 2:
                GD.Print(2);
                break;
            case 3:
                GD.Print(3);
                break;
        }
    }
}
