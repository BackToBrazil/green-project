using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
namespace GreenProject;

public partial class GameSession : Node
{
    public CharacterInstance PlayerInstance { get; private set; } = null;
    public static GameSession Instance { get; private set; }


    private CharacterDefinition _playerDefinition = GD.Load<CharacterDefinition>("res://assets/characters/player/player_definition.tres"); 
    private Array<CharacterInstance> _instances = new Array<CharacterInstance>();
    public override void _Ready()
    {
        Instance = this;

        InstantiatePlayer();

        InstantiateCharacters(GetTree().GetNodesInGroup("spawner"));
    }

    public void InstantiateCharacters(Array<Node> spawners)
    {
        Array<CharacterDefinition> definitions;

        foreach (Node node in spawners)
        {
            definitions = (Array<CharacterDefinition>)node.Call("GetDefinitions");
            Array<int> uids = new Array<int>();

            GD.Print(string.Format("node: {0}\tID: {1}", node.Name, node.GetInstanceId()));
            
            foreach (CharacterDefinition character in definitions)
            {
                if(character != null)
                {
                    GD.Print("\tName: ", character.CharacterName);

                    int id = (int)ResourceUid.Singleton.CreateId();

                    CharacterInstance c = new CharacterInstance(character, id);
                    _instances.Add(c);
                    uids.Add(id);
                    if (character.Type == CharacterDefinition.Controller.PLAYER)
                        PlayerInstance = c;
                }
            }
            node.Call("SetInstances", uids);
            GD.Print('\n');
        }
    }

    public CharacterInstance FindCharacter(int id)
    {
        foreach (CharacterInstance character in _instances)
        {
            if(character.ID == id)
                return character;
        }
        return null;
    }

    private void InstantiatePlayer()
    {
        int id = (int)ResourceUid.Singleton.CreateId();

        PlayerInstance = new CharacterInstance(_playerDefinition, id);
    }
}
