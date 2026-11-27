using Godot;
using Godot.Collections;
using GreenProject.Characters;
using GreenProject.Infrastructure;
using GreenProject.UI;
using System;
using System.Threading.Tasks;
namespace GreenProject.Battle.UI;

public partial class BattleView : StateController
{
    [Signal]
    public delegate void ChosedCommandEventHandler();

    public VBoxContainer EnemiesSprites { get; private set; }
    public VBoxContainer PartySprites {  get; private set; }
    public GridContainer PartyGaugesGrid { get; private set; }
    public GridContainer PartyNamesGrid { get; private set; }
    public GridContainer ActionsGrid {  get; private set; }
    public BoxContainer Bottom {  get; private set; }
    public GridContainer OptionsGrid {  get; private set; }
    public PanelContainer TurnDescription { get; private set; }
    
    public Array<BattleParticipant> Participants { get; private set; }
    public Array<string> Actions = ["attacks", "spells", "items", "flee"];
    public Dictionary<string, State> States = new Dictionary<string, State>();
    public BattleParticipant SelectedMember = null;
    public BattleParticipant SelectedTarget = null;
    public string ActionChosen;
    public string OptionChosen;

    private TextureRect _background;
    private bool _dialogIsOpen = false;

    public override void _EnterTree()
    {
        Initialization init = new Initialization(this);
        States.Add("Initialization", init);

        MemberSelection selection = new MemberSelection(this);
        States.Add("MemberSelection", selection);

        ActionSelection action = new ActionSelection(this);
        States.Add("ActionSelection", action);

        OptionSelection option = new OptionSelection(this);
        States.Add("OptionSelection", option);

        TargetSelection target = new TargetSelection(this);
        States.Add("TargetSelection", target);

        Idle idle = new Idle(this);
        States.Add("Idle", idle);

        Dialog dialog = new Dialog(this);
        States.Add("Dialog", dialog);
    }

    public override void _Ready()
    {
        EnemiesSprites = GetNode<VBoxContainer>("%EnemiesSprites");
        PartySprites = GetNode<VBoxContainer>("%PartySprites");
        PartyGaugesGrid = GetNode<GridContainer>("%PartyStatsGrid");
        PartyNamesGrid = GetNode<GridContainer>("%NamesGrid");
        _background = GetNode<TextureRect>("%Background");
        Bottom = GetNode<BoxContainer>("%Bottom");
        TurnDescription = GetNode<PanelContainer>("%TurnDescription");

        ActionsGrid = GetNode<GridContainer>("%ActionsGrid");

        OptionsGrid = GetNode<GridContainer>("%OptionsGrid");
        OptionsGrid.Call("set_items", Actions);
    }

    public async Task Initialize(Array<BattleParticipant> participants)
    {
        Participants = participants;
        SetInitialState(States["Initialization"]);
        return;
    }
    
    public async Task<Command> RequestCommand()
    {

        ChangeState(States["MemberSelection"]);
        await ToSignal(States["TargetSelection"], TargetSelection.SignalName.TargetSelected);
        return CreateCommand();
    }

    public async Task SayLine(string line)
    {
        if (!object.ReferenceEquals(State, States["Dialog"]))
        {
            GD.Print("CHANGING TO DIALOG STATE\n");
            ChangeState(States["Dialog"]);
        }

        if (State is Dialog state)
        {
            GD.Print("SAYING LINE: " + line);
            await state.SayLine(line);
            return;
        }
    }

    public void RemoveSprite(BattleParticipant participant)
    {
        if(participant.ControlType() == CharacterDefinition.Controller.AI)
        {
            foreach(Node node in EnemiesSprites.GetChildren())
            {
                if(node is ButtonAdapter enemy)
                {
                    if(enemy.Character.Instance == participant.Instance)
                    {
                        EnemiesSprites.RemoveChild(enemy);
                        enemy.QueueFree();
                        break;
                    }
                }
            }
        }
    }

    private Command CreateCommand()
    {
        return new AttackCommand(SelectedMember, SelectedTarget, new PhysicalAttackAction(SelectedMember));
    }
}
