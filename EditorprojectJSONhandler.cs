using Godot;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text.Json;
using System.IO;
public class ProjectJSONProperties
{ 
    public List<string> LastSelectedTiles {  get; set; }
    public List<string> TilesSelectedEver {  get; set; }
    public bool FirstLaunch { get; set; }
}

public partial class EditorprojectJSONhandler : Node3D
{
    private TileCacheGlobal tileCache;
    
    
    public override void _Ready()
    {
        //var configJSON = File.ReadAllText("config.json");
        GD.Print("Shit Running GNG");

        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");

        //ConfigJSON configProperties = JsonSerializer.Deserialize<ConfigJSON>(configJSON);
        GD.Print($"Active Project Name: {tileCache.ActiveProjectName}");

        string projectPath = ProjectSettings.GlobalizePath($"user://projects//{tileCache.ActiveProjectName}//project.json");
        GD.Print($"Active Project Path: {projectPath}");
        var rawJSON = File.ReadAllText(projectPath);

       

        ProjectJSONProperties importProjectJSON = JsonSerializer.Deserialize<ProjectJSONProperties>(rawJSON);

        List<string> currentListed = importProjectJSON.TilesSelectedEver;
        foreach (string s in tileCache.tilesCache)
        {
            if (!currentListed.Contains(s))
            {
                currentListed.Add(s);
            }
        }

        var exportProjectProperties = new ProjectJSONProperties()
        {
            LastSelectedTiles = tileCache.tilesCache,
            TilesSelectedEver = currentListed,
            FirstLaunch = false
        };
        string serializedJSON = JsonSerializer.Serialize(exportProjectProperties);
        File.WriteAllText(projectPath,serializedJSON);
    }
}
