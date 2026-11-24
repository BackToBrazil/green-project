using Godot;
using Godot.Collections;
using GreenProject.Characters;
using GreenProject.Infrastructure;
using GreenProject.UI;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle.UI;

public partial class BattleView : StateController, Mediator
{
    public VBoxContainer EnemiesSprites { get; private set; }
    public VBoxContainer PartySprites {  get; private set; }
    public GridContainer PartyGaugesGrid { get; private set; }
    public GridContainer PartyNamesGrid { get; private set; }
    public GridContainer ActionsGrid {  get; private set; }

    public Array<BattleParticipant> Participants { get; private set; }
    

    private TextureRect _background;
    public BoxContainer Bottom {  get; private set; }
    private GridContainer _optionsGrid;

    public Array<string> Actions = ["attacks", "spells", "items", "flee"];
    private Array<PartyMemberActions> _partyMembers = new Array<PartyMemberActions>();
    public Dictionary<string, State> States = new Dictionary<string, State>();
    public override void _EnterTree()
    {
        Initialization init = new Initialization(this);
        States.Add("Initialization", init);

        MemberSelection selection = new MemberSelection(this);
        States.Add("MemberSelection", selection);
    }

    public override void _Ready()
    {
        EnemiesSprites = GetNode<VBoxContainer>("%EnemiesSprites");
        PartySprites = GetNode<VBoxContainer>("%PartySprites");
        PartyGaugesGrid = GetNode<GridContainer>("%PartyStatsGrid");
        PartyNamesGrid = GetNode<GridContainer>("%NamesGrid");
        _background = GetNode<TextureRect>("%Background");
        Bottom = GetNode<BoxContainer>("%Bottom");


        ActionsGrid = GetNode<GridContainer>("%ActionsGrid");

        _optionsGrid = GetNode<GridContainer>("%OptionsGrid");
        _optionsGrid.Call("set_items", Actions);
    }

    public void Notify(ButtonAdapter button, string message)
    {
        if (message == "chosen")
        {
            if(button.EventType == "actions")
            {
                foreach (PartyMemberActions member in _partyMembers)
                {
                    if (member.CharacterName == button.ButtonText)
                    {
                        member.OpenActionsWindow();
                    }
                }
            }
        }       
    }

    public async Task Initialize(Array<BattleParticipant> participants)
    {
        Participants = participants;
        SetInitialState(States["Initialization"]);
        return;
    }
}
