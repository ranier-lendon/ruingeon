using Godot;
using System;
using Godot.Collections;
using GameGlobals;

/*
    To-Do:
- Create tooltip
*/

public partial class DragAndDrop : TextureRect
{
    private Texture2D _draggedTexture;
    private bool _isDragging = false;

    public event Action<PanelContainer, PanelContainer> ItemSwapped;
    public event Action SlotUpdated;
    
    [Export] public Texture2D _fallbackTexture = null;
    [Export] private string _name = "Test";
    [Export] private Label _qtyLabel;
    [Export] public ItemSlotType _itemSlotType = ItemSlotType.Normal;

    public bool IsEmpty => Texture == _fallbackTexture;
    public string ItemName => IsEmpty ? string.Empty : _name;

    public override void _Notification(int what)
    {
        if (what == NotificationDragEnd && _isDragging)
        {
            if (!GetViewport().GuiIsDragSuccessful())
            {
                Texture = _draggedTexture;
            }
            
            _draggedTexture = _fallbackTexture;
            _isDragging = false;
        }
    }

    public override Variant _GetDragData(Vector2 at)
    {
        if (Texture == _fallbackTexture)
        {
            return default;
        }

        // Data to be passed when dragging
        var Output = new Dictionary<string, Variant>
        {
            ["Texture"] = Texture,
            ["Qty"] = _qtyLabel.Text,
            ["Name"] = _name,
            ["Sender"] = this
        };

        // Get Transparent Texture for preview
        var transUid = ItemLookup.GetTextureUid(_name, TextureType.Transparent);
        var transTexture = GD.Load<Texture2D>(transUid);

        // Drag Preview
        var PreviewTexture = new TextureRect();
        PreviewTexture.Texture = transTexture;
        PreviewTexture.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        PreviewTexture.CustomMinimumSize = new Vector2(48, 48);

        var Preview = new Control();
        Preview.AddChild(PreviewTexture);

        SetDragPreview(Preview);
        _isDragging = true;
        _draggedTexture = Texture;
        Texture = _fallbackTexture;

        return Output;
    }

    public override bool _CanDropData(Vector2 at, Variant data)
    {
        if (data.VariantType != Variant.Type.Dictionary) return false;

        var dictData = data.As<Dictionary<string, Variant>>();
        if (!dictData.ContainsKey("Sender")) return false;

        var sender = dictData["Sender"].As<DragAndDrop>();
        if (sender == null || sender == this) return false;

        string draggedItemName = dictData.ContainsKey("Name") ? dictData["Name"].As<string>() : string.Empty;
        if (_itemSlotType != ItemSlotType.Normal && ItemLookup.GetSlotType(draggedItemName) != _itemSlotType)
        {
            return false;
        }

        if (!IsEmpty && sender._itemSlotType != ItemSlotType.Normal && ItemLookup.GetSlotType(_name) != sender._itemSlotType)
        {
            return false;
        }

        return true;
    }

    public override void _DropData(Vector2 at, Variant data)
    {
        var dictData = data.As<Dictionary<string, Variant>>();
        var sender = dictData["Sender"].As<DragAndDrop>();
        if (sender == null || sender == this) return;

        // Sender Update
        sender.Texture = Texture;
        sender._qtyLabel.Text = _qtyLabel.Text;
        sender._name = _name;

        // Own Update
        Texture = dictData["Texture"].As<Texture2D>();
        _qtyLabel.Text = dictData["Qty"].As<string>();
        _name = dictData["Name"].As<string>();

        ItemSwapped?.Invoke(GetParent() as PanelContainer, sender.GetParent() as PanelContainer);
        sender.SlotUpdated?.Invoke();
        SlotUpdated?.Invoke();
    }

    public void SetItem(Texture2D texture, string name, int qty)
    {
        Texture = texture;
        _name = name;
        _qtyLabel.Text = qty.ToString();
        _draggedTexture = texture;
    }

    public void ClearItem()
    {
        Texture = _fallbackTexture;
        _draggedTexture = _fallbackTexture;
        _isDragging = false;
        _name = "";
        _qtyLabel.Text = "";
    }

    public void UpdateLabel(int amount)
    {
        _qtyLabel.Text = amount.ToString();
    }
}