using Godot;
using System;
using Godot.Collections;

/*
    To-Do:
    - Update Label
    - Create tooltip
*/

public partial class DragAndDrop : TextureRect
{
    private Texture2D _draggedTexture;

    public event Action<PanelContainer, PanelContainer> ItemSwapped;
    
    [Export] public Texture2D _fallbackTexture = null;
    [Export] private string _name = "Test";
    [Export] private Label _qtyLabel;

    public override void _Notification(int what)
    {
        if (what == NotificationDragEnd && !GetViewport().GuiIsDragSuccessful())
        {
            Texture = _draggedTexture;
        }
        
        if (what == NotificationDragEnd && GetViewport().GuiIsDragSuccessful())
        {
            _draggedTexture = _fallbackTexture;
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

        // Drag Preview
        var PreviewTexture = new TextureRect();
        PreviewTexture.Texture = Texture;
        PreviewTexture.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        PreviewTexture.CustomMinimumSize = new Vector2(48, 48);

        var Preview = new Control();
        Preview.AddChild(PreviewTexture);

        SetDragPreview(Preview);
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
        return sender != null && sender != this;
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
    }

    public void SetItem(Texture2D texture, string name, int qty)
    {
        Texture = texture;
        _name = name;
        _qtyLabel.Text = qty.ToString();
    }

    public void ClearItem()
    {
        Texture = _fallbackTexture;
        _draggedTexture = _fallbackTexture;
        _name = "";
        _qtyLabel.Text = "";
    }

    public void UpdateLabel(int amount)
    {
        _qtyLabel.Text = amount.ToString();
    }
}
