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
    
    [Export] private Texture2D _fallbackTexture = null;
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
        return true;
    }

    public override void _DropData(Vector2 at, Variant data)
    {
        var dictData = data.As<Dictionary<string, Variant>>();
        
        // Sender Update
        dictData["Sender"].As<DragAndDrop>().Texture = Texture;
        dictData["Sender"].As<DragAndDrop>()._qtyLabel.Text = _qtyLabel.Text;
        dictData["Sender"].As<DragAndDrop>()._name = _name;
        dictData["Sender"].As<DragAndDrop>()._fallbackTexture = _fallbackTexture;

        // Own Update
        Texture = dictData["Texture"].As<Texture2D>();
        _qtyLabel.Text = dictData["Qty"].As<string>();
        Name = dictData["Name"].As<string>();
        _fallbackTexture = dictData["Texture"].As<Texture2D>();

        // Update Visuals
        
    }
}
