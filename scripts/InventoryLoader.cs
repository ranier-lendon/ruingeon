using Godot;
using System;
using System.Linq;
using System.Collections.Generic;
using GameGlobals;

/*
    To-Do:
    - I track yung items sa loob ng slot. kapag nasa loob na siya ng slot wag
    na mag create ng panibago but instead update the existing one.
    Plan:
    - Gumawa ng dict para sa tracking ng slot ng bawat item.
    - I update sa dictionary yung slot kapag nag ii swap or move ng item.
*/

public partial class InventoryLoader : GridContainer
{
    public enum InventorySource
    {
        Inventory, 
        Stash
    }

    [Export] private InventorySource Source;

    private Dictionary<string, PanelContainer> ItemSlotTrack = new();
    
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

        foreach (Node childNode in GetChildren())
        {
            if (childNode is PanelContainer slot && slot.GetChildCount() > 0 && slot.GetChild(0) is DragAndDrop slotScript)
            {
                slotScript.ItemSwapped -= UpdateSlotTrack;
            }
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

        foreach (Node childNode in GetChildren())
        {
            if (childNode is PanelContainer slot && slot.GetChildCount() > 0 && slot.GetChild(0) is DragAndDrop slotScript)
            {
                slotScript.ItemSwapped += UpdateSlotTrack;
            }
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
        GD.Print("Inventory: " + string.Join(", ", inventory));
        GD.Print("Tracker: " + string.Join(", ", ItemSlotTrack));

        // Remove items from tracker/UI that are no longer in inventory
        var removedItems = ItemSlotTrack.Keys
            .Where(id => !inventory.TryGetValue(id, out int count) || count <= 0)
            .ToList();

        foreach (string removedId in removedItems)
        {
            if (ItemSlotTrack[removedId].GetChild(0) is DragAndDrop removedScript)
            {
                removedScript.ClearItem();
            }
            ItemSlotTrack.Remove(removedId);
        }

        foreach (var entry in inventory)
        {
            string itemID = entry.Key;
            int itemCount = entry.Value;
            if (itemCount <= 0) continue;

            // Check if item is already in the tracker
            if (ItemSlotTrack.TryGetValue(itemID, out PanelContainer trackedSlot))
            {
                if (trackedSlot.GetChild(0) is DragAndDrop script)
                {
                    script.UpdateLabel(itemCount);
                }
                continue;
            }

            // Find an empty slot for newly added items instead of overwriting GetChild(i)
            PanelContainer emptySlot = FindFirstEmptySlot();
            if (emptySlot == null)
            {
                GD.PushWarning($"No empty slot available for item '{itemID}'.");
                continue;
            }

            string textureUid = ItemLookup.GetTextureUid(itemID, TextureType.Background);
            if (string.IsNullOrEmpty(textureUid))
            {
                textureUid = ItemLookup.GetTextureUid(itemID, TextureType.Transparent);
            }

            Texture2D texture = !string.IsNullOrEmpty(textureUid) ? GD.Load<Texture2D>(textureUid) : null;

            if (emptySlot.GetChild(0) is DragAndDrop slotScript)
            {
                slotScript.SetItem(texture, itemID, itemCount);
                ItemSlotTrack.Add(itemID, emptySlot);
            }
        }
    }

    private PanelContainer FindFirstEmptySlot()
    {
        foreach (Node childNode in GetChildren())
        {
            if (childNode is PanelContainer slot && !ItemSlotTrack.ContainsValue(slot))
            {
                return slot;
            }
        }

        return null;
    }

    private void UpdateSlotTrack(PanelContainer item1, PanelContainer item2)
    {
        if (item1 == null || item2 == null || item1 == item2) return;

        string key1 = ItemSlotTrack.FirstOrDefault(x => x.Value == item1).Key;
        string key2 = ItemSlotTrack.FirstOrDefault(x => x.Value == item2).Key;

        if (key1 != null)
        {
            ItemSlotTrack[key1] = item2;
        }

        if (key2 != null)
        {
            ItemSlotTrack[key2] = item1;
        }
    }
}
