using Godot;
using System;

public partial class ChooseMesh : StaticBody3D
{
    private string _dungeon;
    private Node3D _meshes;

    public override void _Ready()
    {
        _dungeon = GameManager.Instance.DungeonRun.CurrentDungeon;
        _meshes = GetNode<Node3D>("Meshes");

        ShowMesh();
    }

    private void ShowMesh()
    {
        foreach (MeshInstance3D mesh in _meshes.GetChildren())
        {
            mesh.Visible = false;
        }

        _meshes.GetNode<MeshInstance3D>(_dungeon).Visible = true;
    }
}
