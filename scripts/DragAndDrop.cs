using Godot;
using System;

/*
    To-Do:
    - Fuck
    - Pass InventorySlot Reference
*/

public partial class DragAndDrop : TextureRect
{
    private Texture2D _draggedTexture;

    public override void _Notification(int what)
    {
        if (what == NotificationDragEnd && !GetViewport().GuiIsDragSuccessful())
        {
            Texture = _draggedTexture;
        }
        
        if (what == NotificationDragEnd && GetViewport().GuiIsDragSuccessful())
        {
            _draggedTexture = null;
        }
    }

    public override Variant _GetDragData(Vector2 at)
    {
        var PreviewTexture = new TextureRect();
        PreviewTexture.Texture = Texture;
        PreviewTexture.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        PreviewTexture.CustomMinimumSize = new Vector2(48, 48);

        var Preview = new Control();
        Preview.AddChild(PreviewTexture);

        SetDragPreview(Preview);
        _draggedTexture = Texture;
        Texture = null;

        return _draggedTexture;
    }

    public override bool _CanDropData(Vector2 at, Variant data)
    {
        return true;
    }

    public override void _DropData(Vector2 at, Variant data)
    {
        Texture = data.As<Texture2D>();
    }
}
