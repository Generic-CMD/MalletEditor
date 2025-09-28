using Godot;
using System;

public partial class ConfirmationPopupController : Popup
{
    Button YesButton;
    Button NoButton;
    public override void _Ready()
    {
        YesButton = GetNode<Button>("PanelContainer/HBoxContainer/Button");
        NoButton = GetNode<Button>("PanelContainer/HBoxContainer/Button2");
    }

}


