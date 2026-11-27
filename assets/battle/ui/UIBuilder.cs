using Godot;
using GreenProject.Characters;
using GreenProject.Infrastructure;
using System;
using System.Threading.Tasks;
using static Godot.Control;
namespace GreenProject.Battle.UI;

public partial class UIBuilder : Node
{
    private BattleView _client = null;

    public UIBuilder(BattleView client)
    {
        _client = client;
    }

    public async Task BuildParticipantDisplay(BattleParticipant participant)
    {
        CharacterDefinition definition = participant.Instance.Definition;
        CharacterInstance instance = participant.Instance;
        CharacterDefinition.Controller type = participant.Instance.Definition.Type;

        await CreateSprite(participant);
        await CreateGauge(instance.CurrentHP, definition.BaseHP, instance.CurrentMP,
            definition.BaseMP, type);

        return;
    }

    private async Task CreateSprite(BattleParticipant participant)
    {
        //TextureButton b = new TextureButton();
        //b.TextureNormal = texture;
        //b.IgnoreTextureSize = true;
        //b.StretchMode = TextureButton.StretchModeEnum.KeepAspectCentered;
        //b.SizeFlagsVertical = TextureButton.SizeFlags.ExpandFill;

        ButtonAdapter b = new ButtonAdapter(participant);
        b.Icon = participant.Instance.Definition.Portrait;
        b.ExpandIcon = true;
        b.IconAlignment = HorizontalAlignment.Center;
        b.SizeFlagsVertical = TextureButton.SizeFlags.ExpandFill;

        if (participant.Instance.Definition.Type == CharacterDefinition.Controller.AI)
            _client.EnemiesSprites.AddChild(b);
        else
            _client.PartySprites.AddChild(b);
        return;
    }

    private async Task CreateGauge(float currentHP, float baseHP, 
        float currentMP, float baseMP, CharacterDefinition.Controller type)
    {
        if (type == CharacterDefinition.Controller.PLAYER)
        {
            HBoxContainer hBox = new HBoxContainer();
            hBox.SizeFlagsHorizontal = SizeFlags.ExpandFill;

            Gauge hp = new Gauge(Gauge.GaugeKind.HP, currentHP, baseHP);
            hp.SizeFlagsHorizontal = SizeFlags.ExpandFill;

            Gauge mp = new Gauge(Gauge.GaugeKind.MP, currentMP, baseMP);
            mp.SizeFlagsHorizontal = SizeFlags.ExpandFill;

            hBox.AddChild(hp);
            hBox.AddChild(mp);
            _client.PartyGaugesGrid.AddChild(hBox);
        }
        return;
    }
}
