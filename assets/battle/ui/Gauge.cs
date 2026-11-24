using Godot;
using System;
namespace GreenProject.Battle.UI;

[GlobalClass]
public partial class Gauge : VBoxContainer
{
    public enum GaugeKind
    {
        HP,
        MP,
        EXP
    }

    public GaugeKind Kind { get; private set; } = GaugeKind.HP;
    public float Value { get; private set; } = 100f;
    public float MaxValue { get; private set; } = 100f;

    private GDScript _script = GD.Load<GDScript>("res://addons/ps1_rpg_menu/menu/gauge.gd");
    private Node _node;

    public Gauge(GaugeKind kind, float value, float maxValue)
    {
        
        _node = (Node)_script.New();
        SetMaxValue(maxValue);
        SetKind(kind);
        AddChild(_node);
    }
    public void SetKind(GaugeKind kind)
    {
        Kind = kind;
        switch (Kind)
        {
            case GaugeKind.HP:
                _node.Set("kind", "hp");
                break;
            case GaugeKind.MP:
                _node.Set("kind", "mp");
                break;
            case GaugeKind.EXP:
                _node.Set("kind", "exp");
                break;
        }
    }

    public void SetValue(float value)
    {
        //Value = Mathf.Max(value, 0.001f);
        _node.Set("value", value);
    }

    public void SetMaxValue(float maxValue)
    {
        //MaxValue = Mathf.Max(Value, maxValue);
        _node.Set("max_value", MaxValue);
    }
}
