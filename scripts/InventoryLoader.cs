using Godot;
using System;
using System.Linq;
using System.Collections.Generic;
using GameGlobals;

public partial class InventoryLoader : GridContainer
{
    public enum InventorySource
    {
        Inventory, 
        Stash
    }

    [Export] private InventorySource Source;
    
    public override void _ExitTree()
    {
        if (Source == InventorySource.Inventory)
        {
            GameManager.Instance.DropCollected -= RefreshInventory;
        }
        else if (Source == InventorySource.Stash)
        {
            GameManager.Instance.StashUpdated -= RefreshInventory;
        }
    }

    public override void _Ready()
    {
        if (Source == InventorySource.Inventory)
        {
            GameManager.Instance.DropCollected += RefreshInventory;
        }
        else if (Source == InventorySource.Stash)
        {
            GameManager.Instance.StashUpdated += RefreshInventory;
        }

        RefreshInventory();
    }

    private void RefreshInventory()
    {
        // Get inventory based on source
        Dictionary<string, int> inventory = null;
        if (Source == InventorySource.Inventory)
        {
            inventory = GameManager.Instance.DungeonRun.AcquiredItems;
        }
        else if (Source == InventorySource.Stash)
        {
            inventory = GameManager.Instance.PlayerProfile.Inventory;
        }

        if (inventory == null) return;
        
        for (int i = 0; i < inventory.Count; i++)
        {
            var child = GetChild(i) as PanelContainer;
            if (child == null) continue;

            // Look for data of the item
            string itemID = inventory.ElementAt(i).Key;
            int itemCount = inventory.ElementAt(i).Value;
            string textureUid = ItemLookup.GetTextureUid(itemID, TextureType.Transparent);
            Texture2D texture = GD.Load<Texture2D>(textureUid);

            // Child Nodes
            var textureRect = child.GetNode<TextureRect>("TextureRect");
            var amountLabel = child.GetNode<Label>("MarginContainer/Label");

            // Update Data
            textureRect.Texture = texture;
            amountLabel.Text = itemCount.ToString();
        }
    }
}
