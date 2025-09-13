using Godot;
using System;

using MSenv = System.Environment;
using System.Text.Json;
using System.IO;
using System.Collections.Generic;
public class ConfigJSON
{
    public string swappdata {  get; set; }
    public string swsteamdata { get; set; }
}
public partial class Firststart : Control
{
    //TODO: Naming convention
    private string configDir = ProjectSettings.GlobalizePath("user://config.json");
    Panel titleScreen;
    LineEdit appdataEdit;   
    LineEdit steamdataEdit;
    Button continueMallet;
    List<string> potentialSWpaths = new List<string>()
    {
        @"C:\Program Files (x86)\Steam\steamapps\common\Stormworks",
        @"D:\SteamLibrary\steamapps\common\Stormworks",
        @"E:\SteamLibrary\steamapps\common\Stormworks",
        @"F:\SteamLibrary\steamapps\common\Stormworks"
    };




    public override void _Ready()
    {
        titleScreen = GetNode<Panel>("Panel");
        appdataEdit = titleScreen.GetNode<LineEdit>("adata_edit");
        steamdataEdit = titleScreen.GetNode<LineEdit>("stdata_edit");
        continueMallet = titleScreen.GetNode<Button>("Button");

        continueMallet.Pressed += advanceButton;

        appdataEdit.Text = @$"{MSenv.GetFolderPath(MSenv.SpecialFolder.ApplicationData)}\Stormworks";
        foreach (string s in potentialSWpaths)
        {   
            if (Directory.Exists(s))
            {
                steamdataEdit.Text = s;
            }
        }

    }
    private void advanceButton()
    {
        
        var configJSON = new ConfigJSON()
        {
            swappdata = appdataEdit.Text,
            swsteamdata = steamdataEdit.Text
        };
        string serializedJSON = JsonSerializer.Serialize(configJSON);
        File.Create(configDir).Close();
        File.WriteAllText(configDir,serializedJSON);
        Directory.CreateDirectory(ProjectSettings.GlobalizePath("user://MapBinCache"));
        GetTree().ChangeSceneToFile("res://Start.tscn");

    }
}
