using System;
using Godot;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.Editor;

[GlobalClass]

public partial class MalletSaveManager : Node
{
	private float SaveInterval;
	private bool AutosaveOn;
	private Timer AutosaveTimer;
	[Export] private Label SavedLabel;
	[Export] private StormworksScene StormworksScene;
	public override void _Ready()
	{
		var json = MalletProjectJSONManager.DeserializeJSON();
		try
		{
			AutosaveTimer = new Timer();
			AddChild(AutosaveTimer);
			SaveInterval = (float)json.AutosaveInterval;
			AutosaveOn = (bool)json.Autosave;
			AutosaveTimer.WaitTime = (SaveInterval * 60);
			AutosaveTimer.Paused = !AutosaveOn;
			AutosaveTimer.Start();
			AutosaveTimer.Timeout += () => SaveCurrent(true);
			SettingsSaveHandler.OnSettingsSaved += UpdateTimerParameters;
		}
		catch (Exception ex)
		{
			ExceptionDialog.Instance("Failed to find autosave settings!", ex);
		}
		
	}

	public override void _ExitTree()
	{
		SettingsSaveHandler.OnSettingsSaved -= UpdateTimerParameters;
	}

	private void UpdateTimerParameters()
	{
		var json = MalletProjectJSONManager.DeserializeJSON();
		try
		{
			SaveInterval = (float)json.AutosaveInterval;
			AutosaveOn = (bool)json.Autosave;
			AutosaveTimer.WaitTime = (SaveInterval * 60);
			AutosaveTimer.Paused = !AutosaveOn;
		}
		catch (Exception ex)
		{
			ExceptionDialog.Instance("Failed to find autosave settings!", ex);
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (Input.IsActionJustPressed("save"))
		{
			SaveCurrent();
		}
	}

	public void SaveCurrent(bool auto = false)
	{
		try
		{
			StormworksScene.Save();
			if (!auto)
			{
				NotificationDialog.Instance("Project saved!");
			}
			else
			{
				SavedLabel.Visible = true;
				var timer = new Timer();
				AddChild((timer));
				timer.WaitTime = 2;
				timer.Start();
				timer.OneShot = true;
				timer.Timeout += () => 
				{
					SavedLabel.Visible = false; 
					RemoveChild((timer)); 
					timer.QueueFree();
				};

			}
		}
		catch (Exception ex)
		{
			ExceptionDialog.Instance("Failed to save project!", ex);
		}
	}
}