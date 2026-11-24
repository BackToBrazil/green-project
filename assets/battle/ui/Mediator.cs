using Godot;
using GreenProject.Infrastructure;
using System;
namespace GreenProject.Battle.UI;

public interface Mediator
{
    public void Notify(ButtonAdapter button, string message);
}
