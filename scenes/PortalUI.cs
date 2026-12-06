using Godot;
using System;

public partial class PortalUI : Control
{
    [Export] public Button ContinueButton;
    [Export] public Button ExitButton;
    [Export] public Button CancelButton;
    [Export] public Button CloseButton;

    public override void _Ready()
    {
        ContinueButton.Pressed += OnContinueButtonPressed;
        ExitButton.Pressed += OnExitButtonPressed;
        CancelButton.Pressed += OnCancelButtonPressed;
        CloseButton.Pressed += OnCloseButtonPressed;
    }

    private void OnContinueButtonPressed()
    {
        GameManager.Instance.ContinueDungeon();
    }

    private void OnExitButtonPressed()
    {
        GameManager.Instance.ExitDungeon();
    }

    private void OnCancelButtonPressed()
    {
        Hide();
    }

    private void OnCloseButtonPressed()
    {
        Hide();
    }
}
