using Godot;
using System;

/// <summary>
/// Orchestrates a skippable 3.5-4.5s boss intro sequence:
/// locks player input, pans the camera to the boss, plays roar/title card,
/// returns to the gameplay camera, and hands off to combat.
/// </summary>
public partial class BossIntroDirector : Node
{
    [Export] public Camera3D CutsceneCamera;
    [Export] public string BossName = "BEHEMOTH";
    [Export] public string BossEpithet = "Warden of the Ruin";

    [Export] public float PanInDuration = 0.8f;
    [Export] public float HoldDuration = 2.0f;
    [Export] public float PanOutDuration = 0.8f;
    [Export] public Vector3 BossCameraOffset = new(0f, 4.5f, 8.5f);
    [Export] public Vector3 BossLookOffset = new(0f, 2.2f, 0f);

    private bool _isPlaying = false;
    private Enemy _boss;
    private BossController _bossController;
    private BossStatUI _bossStatUI;
    private PlayerControl _player;
    private Camera3D _gameplayCamera;
    private Transform3D _originalCameraTransform;
    private bool _usingDedicatedCamera = false;
    private Tween _sequenceTween;
    private Action _onComplete;

    public bool IsPlaying => _isPlaying;

    public void PlayIntro(Enemy boss, BossStatUI bossStatUI, Action onComplete)
    {
        if (_isPlaying || boss == null)
        {
            onComplete?.Invoke();
            return;
        }

        _isPlaying = true;
        _boss = boss;
        _bossController = boss.GetNodeOrNull<BossController>("BossController");
        _bossStatUI = bossStatUI;
        _onComplete = onComplete;

        _player = GetTree().GetFirstNodeInGroup("player") as PlayerControl;
        _player?.SetInputLocked(true);

        _gameplayCamera = GetViewport().GetCamera3D();
        if (_gameplayCamera != null)
        {
            _originalCameraTransform = _gameplayCamera.GlobalTransform;
        }

        Camera3D activeCam = CutsceneCamera ?? _gameplayCamera;
        _usingDedicatedCamera = CutsceneCamera != null;

        if (_usingDedicatedCamera && _gameplayCamera != null)
        {
            CutsceneCamera.GlobalTransform = _gameplayCamera.GlobalTransform;
            CutsceneCamera.MakeCurrent();
        }

        _bossController?.EmitSignal(BossController.SignalName.IntroStarted);

        Vector3 forward = boss.Visuals != null && IsInstanceValid(boss.Visuals)
            ? boss.Visuals.GlobalTransform.Basis.Z
            : boss.GlobalTransform.Basis.Z;
        forward.Y = 0f;
        forward = forward.LengthSquared() > 0.0001f ? forward.Normalized() : Vector3.Back;

        float camDistance = new Vector2(BossCameraOffset.X, BossCameraOffset.Z).Length();
        if (camDistance < 0.01f)
            camDistance = 8.5f;

        Vector3 bossTargetPos = boss.GlobalPosition + Vector3.Up * 1.6f;
        Vector3 camFocusPos = boss.GlobalPosition + forward * camDistance + Vector3.Up * BossCameraOffset.Y;
        Transform3D focusTransform = new Transform3D(Basis.Identity, camFocusPos)
            .LookingAt(bossTargetPos, Vector3.Up);

        _sequenceTween?.Kill();
        _sequenceTween = CreateTween();

        if (activeCam != null)
        {
            _sequenceTween.TweenProperty(activeCam, "global_transform", focusTransform, PanInDuration)
                .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.InOut);
        }
        else
        {
            _sequenceTween.TweenInterval(PanInDuration);
        }

        _sequenceTween.TweenCallback(Callable.From(TriggerBossReveal));
        _sequenceTween.TweenInterval(HoldDuration);

        if (activeCam != null && _gameplayCamera != null)
        {
            _sequenceTween.TweenProperty(activeCam, "global_transform", _originalCameraTransform, PanOutDuration)
                .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.InOut);
        }
        else
        {
            _sequenceTween.TweenInterval(PanOutDuration);
        }

        _sequenceTween.TweenCallback(Callable.From(FinishIntro));
    }

    public override void _Input(InputEvent @event)
    {
        if (!_isPlaying) return;

        if (@event.IsActionPressed("ui_cancel") || @event.IsActionPressed("ui_accept"))
        {
            GetViewport().SetInputAsHandled();
            SkipIntro();
        }
    }

    public void SkipIntro()
    {
        if (!_isPlaying) return;
        FinishIntro();
    }

    private void TriggerBossReveal()
    {
        if (_boss != null && IsInstanceValid(_boss))
        {
            var audio = _boss.GetNodeOrNull<BossAudioController>("BossAudioController");
            audio?.PlayRoar();
        }

        _bossStatUI?.ShowTitleCard(BossName, BossEpithet, 0.35f, 1.5f, 0.5f);
    }

    private void FinishIntro()
    {
        if (!_isPlaying) return;
        _isPlaying = false;

        _sequenceTween?.Kill();
        _sequenceTween = null;

        _bossStatUI?.HideTitleCardImmediate();

        if (_usingDedicatedCamera && _gameplayCamera != null && IsInstanceValid(_gameplayCamera))
        {
            _gameplayCamera.MakeCurrent();
        }
        else if (_gameplayCamera != null && IsInstanceValid(_gameplayCamera))
        {
            _gameplayCamera.GlobalTransform = _originalCameraTransform;
        }

        _player?.SetInputLocked(false);
        _bossController?.EmitSignal(BossController.SignalName.IntroFinished);

        var callback = _onComplete;
        _onComplete = null;
        callback?.Invoke();
    }
}
