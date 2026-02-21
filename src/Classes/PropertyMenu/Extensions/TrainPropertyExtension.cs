using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using System;
using System.Collections.Generic;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class TrainPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksTrain AttachedTrain;

		public TrainPropertyExtension(StormworksTrain attachedTrain)
		{
			AttachedTrain = attachedTrain;
		}

		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Train");

			TreeItem idItem = extensionRoot.CreateChild();
			idItem.SetText(0, "ID");
			idItem.SetText(1, AttachedTrain.Id);
			idItem.SetEditable(1, true);

			TreeItem parentItem = extensionRoot.CreateChild();
			parentItem.SetText(0, "Parent ID");
			parentItem.SetText(1, AttachedTrain.ParentId);
			parentItem.SetEditable(1, true);

			TreeItem linksRoot = extensionRoot.CreateChild();
			linksRoot.SetText(0, "Links");

			if (AttachedTrain.Links == null)
				AttachedTrain.Links = new List<string>();

			for (int i = 0; i < AttachedTrain.Links.Count; i++)
			{
				TreeItem linkItem = linksRoot.CreateChild();
				linkItem.SetText(0, $"Link {i}");
				linkItem.SetText(1, AttachedTrain.Links[i]);
				linkItem.SetEditable(1, true);
			}

			TreeItem addButton = linksRoot.CreateChild();
			addButton.SetText(0, "Add Link");
			addButton.AddButton(0, GetAddIcon(), 0);
		}

		public void HandleItemEdited(TreeItem editedItem)
		{
			var parent = editedItem.GetParent();
			if (parent == null) return;

			var parentText = parent.GetText(0);
			int index = editedItem.GetIndex();

			if (parentText == "Train")
			{
				switch (index)
				{
					case 0:
						AttachedTrain.Id = editedItem.GetText(1);
						editedItem.SetText(1, AttachedTrain.Id);
						break;
					case 1:
						AttachedTrain.ParentId = editedItem.GetText(1);
						break;
				}
			}
			else if (parentText == "Links")
			{
				if (index < AttachedTrain.Links.Count)
				{
					AttachedTrain.Links[index] = editedItem.GetText(1);
				}
			}
		}

		public void HandleButtonClicked(TreeItem clickedItem, long column, long id, long mouseButtonIndex)
		{
			if (clickedItem.GetText(0) == "Add Link")
			{
				if (AttachedTrain.Links == null)
					AttachedTrain.Links = new List<string>();

				AttachedTrain.Links.Add("new_link");
			}
		}

		private Texture2D GetAddIcon()
		{
			return GD.Load<Texture2D>("res://icons/add_icon.svg");
		}
	}
}
