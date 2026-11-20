using Godot;
using Godot.Collections;
using GreenProject.Characters;
using System;
namespace GreenProject;

public partial class GameSession : Node
{
    private Array<CharacterInstance> _instances = new Array<CharacterInstance>();

    public GameSession Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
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
                }
            }
            node.Call("SetInstances", uids);
            GD.Print('\n');
        }
    }
}
