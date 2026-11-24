using Godot;
using GreenProject.Characters;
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

    public async Task BuildParticipantDisplay(CharacterInstance character)
    {
        CharacterDefinition.Controller type = character.Definition.Type;

        await CreateSprite(character.Definition.Portrait, type);
        await CreateGauge(character.CurrentHP, character.Definition.BaseHP, character.CurrentMP,
            character.Definition.BaseMP, type);

        return;
    }

    private async Task CreateSprite(Texture2D texture, CharacterDefinition.Controller type)
    {
        TextureButton b = new TextureButton();
        b.TextureNormal = texture;
        b.IgnoreTextureSize = true;
        b.StretchMode = TextureButton.StretchModeEnum.KeepAspectCentered;
        b.SizeFlagsVertical = TextureButton.SizeFlags.ExpandFill;

        if (type == CharacterDefinition.Controller.AI)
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
