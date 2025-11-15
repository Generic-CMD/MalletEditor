using Godot;
using System;
using Mallet.src.Singletons;
public partial class EditorSettingsControl : PanelContainer
{
    [Export] CanvasLayer EditorTab;
    private float XSens;
    private float YSens;
    LineEdit XLabel;
    LineEdit YLabel;
    public override void _Ready()
    {
        var save = GetNode<Button>("menucontrols/save");
        var discard = GetNode<Button>("menucontrols/discard");
        var SensContainer = GetNode<HBoxContainer>("settings/CamSens");

        EditorTab = GetNode<CanvasLayer>("/root/Root/EditorSettings");
        save.Pressed += saved;
        discard.Pressed += discarded;

        XLabel = SensContainer.GetNode<LineEdit>("X");
        YLabel = SensContainer.GetNode<LineEdit>("Y");

        XLabel.TextChanged += xChanged;
        YLabel.TextChanged += yChanged;
    }

    private void yChanged(string newText)
    {
        if (!float.TryParse(newText, out YSens))
        {
            
            YLabel.Text = YSens.ToString();
            return;
        }
        GD.Print(YSens);
    }

    private void xChanged(string newText)
    {
        if (!float.TryParse(newText, out XSens))
        {
           
            XLabel.Text = XSens.ToString();
            return;
        }
        GD.Print(XSens);
    }

    private void discarded()
    {
        EditorTab.Visible = false;
    }

    private void saved()
    {
        EditorTab.Visible = false;
        EditorPreferences.CameraYSens = YSens;
        EditorPreferences.CameraXSens = XSens;
    }
}
