using Godot;
using GameGlobals;

public partial class LoadoutSync : VBoxContainer
{
    [Export] private DragAndDrop _primaryWeaponSlot;
    [Export] private DragAndDrop _secondaryWeaponSlot;
    [Export] private DragAndDrop _potionSlot1;
    [Export] private DragAndDrop _potionSlot2;
    [Export] private DragAndDrop _potionSlot3;

    private DragAndDrop[] _weaponSlots;
    private DragAndDrop[] _potionSlots;

    public override void _Ready()
    {
        _weaponSlots = new[] { _primaryWeaponSlot, _secondaryWeaponSlot };
        _potionSlots = new[] { _potionSlot1, _potionSlot2, _potionSlot3 };

        foreach (DragAndDrop slot in _weaponSlots)
        {
            if (slot != null) slot.SlotUpdated += SyncToRuntime;
        }

        foreach (DragAndDrop slot in _potionSlots)
        {
            if (slot != null) slot.SlotUpdated += SyncToRuntime;
        }

        LoadFromRuntime();
    }

    public override void _ExitTree()
    {
        if (_weaponSlots != null)
        {
            foreach (DragAndDrop slot in _weaponSlots)
            {
                if (slot != null) slot.SlotUpdated -= SyncToRuntime;
            }
        }

        if (_potionSlots != null)
        {
            foreach (DragAndDrop slot in _potionSlots)
            {
                if (slot != null) slot.SlotUpdated -= SyncToRuntime;
            }
        }
    }

    private void LoadFromRuntime()
    {
        PlayerRuntime runtime = GameManager.Instance?.PlayerRuntime;
        if (runtime == null) return;

        ApplySlotArray(_weaponSlots, runtime.Weapons);
        ApplySlotArray(_potionSlots, runtime.Potions);
    }

    private void SyncToRuntime()
    {
        PlayerRuntime runtime = GameManager.Instance?.PlayerRuntime;
        if (runtime == null) return;

        for (int i = 0; i < _weaponSlots.Length; i++)
        {
            runtime.SetWeapon(i, _weaponSlots[i]?.ItemName);
        }

        for (int i = 0; i < _potionSlots.Length; i++)
        {
            runtime.SetPotion(i, _potionSlots[i]?.ItemName);
        }
    }

    private static void ApplySlotArray(DragAndDrop[] slots, string[] itemIds)
    {
        if (slots == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            DragAndDrop slot = slots[i];
            if (slot == null) continue;

            string itemId = (itemIds != null && i < itemIds.Length) ? itemIds[i] : null;
            if (string.IsNullOrEmpty(itemId))
            {
                slot.ClearItem();
                continue;
            }

            string textureUid = ItemLookup.GetTextureUid(itemId, TextureType.Transparent);
            if (string.IsNullOrEmpty(textureUid))
            {
                textureUid = ItemLookup.GetTextureUid(itemId, TextureType.Background);
            }

            Texture2D texture = !string.IsNullOrEmpty(textureUid) ? GD.Load<Texture2D>(textureUid) : null;
            slot.SetItem(texture, itemId, 1);
        }
    }
}
