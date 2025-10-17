using System;
using System.IO;
using System.Text.Json;
using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Singletons;

public partial class StartScreenSettings : Panel
{
    LineEdit appdataEdit;
    LineEdit steamdataEdit;
    Button saveButton;
    Button discardButton;
    Panel titleScreen;
    string jsonString;
    private string configDir = ProjectSettings.GlobalizePath("user://config.json");

    public override void _Ready()
    {

        titleScreen = GetParent().GetNode<Panel>("Panel");
        appdataEdit = GetNode<LineEdit>("adata_edit");
        steamdataEdit = GetNode<LineEdit>("stdata_edit");
        saveButton = GetNode<Button>("save");
        discardButton = GetNode<Button>("discard");

        saveButton.Pressed += saved;
        discardButton.Pressed += discard;

        VisibilityChanged += setVisible;


    }

    private void setVisible()
    {
        if (!Visible)
        {
            return;
        }
        var jsonRaw = File.ReadAllText(configDir);
        var jsonData = JsonSerializer.Deserialize<ConfigJSON>(jsonRaw);
        appdataEdit.Text = jsonData.SWAppDataDirectory;
        steamdataEdit.Text = jsonData.SWSteamDirectory;
        EditorPreferences.StormworksSteamDirectory = jsonData.SWSteamDirectory;

    }
    //TODO: Convert to use JSON static class
    private void saved()
    {
        var configJSON = new ConfigJSON()
        {
            SWAppDataDirectory = appdataEdit.Text,
            SWSteamDirectory = steamdataEdit.Text
        };

        var jsonSerial = JsonSerializer.Serialize(configJSON);
        File.WriteAllText(configDir, jsonSerial);

        Visible = false;
        titleScreen.Visible = true;
    }
    private void discard()
    {
        Visible = false;
        titleScreen.Visible = true;
    }
}