using Godot;
using Godot.Collections;
using System;
namespace GreenProject.Characters;

[GlobalClass]
public partial class CharacterDefinition : Resource
{
    public enum Controller
    {
        PLAYER,
        AI
    }

    [Export]
    public string CharacterName { get; private set; }
    [Export]
    public Controller Type { get; private set; }
    [Export]
    public Texture2D Portrait { get; private set; }
    [Export]
    public SpriteFrames Sprites { get; private set; }
    [Export]
    public float BaseHP {  get; private set; }
    [Export]
    public float BaseMP {  get; private set; }
    [Export]
    public Array<string> Actions { get; private set; }
    [Export]
    public Array<string> Attacks { get; private set; }
    [Export]
    public Array<string> Spells { get; private set; }
    [Export]
    public Array<string> Items { get; private set; }
}
