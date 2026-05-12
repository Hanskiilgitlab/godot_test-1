using Godot;

public partial class Node2d : Node2D
{
	private const float DangerFrameThickness = 5.0f;
	private const float GoalFrameThickness = 5.0f;
	private const float GoalPadding = 10.0f;
	private const float GoalTimerGap = 10.0f;
	private const double GoalHoldDuration = 5.0;
	private const float HoverScale = 1.1f;
	private const string MainMenuScenePath = "res://MainMenu.tscn";
	private const string GameOverScenePath = "res://GameOver.tscn";
	private static readonly Color GoalIdleColor = new(0.0f, 0.85f, 0.2f, 1.0f);
	private static readonly Color GoalActiveColor = new(0.7f, 1.0f, 0.0f, 1.0f);
	private static readonly Vector2 GoalTimerSize = new(44, 44);

	private Sprite2D _icon;
	private Button _backToTitleButton;
	private Button _winBackToTitleButton;
	private ColorRect _goalTop;
	private ColorRect _goalBottom;
	private ColorRect _goalLeft;
	private ColorRect _goalRight;
	private ColorRect _winOverlay;
	private Control _goalFrame;
	private GoalTimerView _goalTimer;
	private Label _goalTimerLabel;
	private bool _dragging;
	private bool _gameOverTriggered;
	private bool _goalCountdownActive;
	private bool _levelCleared;
	private Vector2 _dragOffset;
	private Vector2 _lastViewportSize;
	private Rect2 _goalRect;
	private double _goalHoldTimer;

	public override void _Ready()
	{
		_icon = GetNode<Sprite2D>("Sprite2D");
		_backToTitleButton = GetNode<Button>("Hud/BackToTitleButton");
		_winBackToTitleButton = GetNode<Button>("Hud/WinOverlay/DialogPanel/DialogContent/BackToTitleButton");
		_goalFrame = GetNode<Control>("Hud/GoalFrame");
		_goalTop = GetNode<ColorRect>("Hud/GoalFrame/Top");
		_goalBottom = GetNode<ColorRect>("Hud/GoalFrame/Bottom");
		_goalLeft = GetNode<ColorRect>("Hud/GoalFrame/Left");
		_goalRight = GetNode<ColorRect>("Hud/GoalFrame/Right");
		_goalTimer = GetNode<GoalTimerView>("Hud/GoalFrame/GoalTimer");
		_goalTimerLabel = GetNode<Label>("Hud/GoalFrame/GoalTimer/TimeLabel");
		_winOverlay = GetNode<ColorRect>("Hud/WinOverlay");
		_backToTitleButton.Pressed += OnBackToTitleButtonPressed;
		_winBackToTitleButton.Pressed += OnBackToTitleButtonPressed;
		UpdateGoalFrameLayout();
		ResetGoalCountdown();
		GD.Print("Godot C# test project ready.");
	}

	public override void _ExitTree()
	{
		if (_backToTitleButton != null)
		{
			_backToTitleButton.Pressed -= OnBackToTitleButtonPressed;
		}

		if (_winBackToTitleButton != null)
		{
			_winBackToTitleButton.Pressed -= OnBackToTitleButtonPressed;
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (_gameOverTriggered || _levelCleared)
		{
			return;
		}

		if (@event is not InputEventMouseButton mouseButton ||
			mouseButton.ButtonIndex != MouseButton.Left)
		{
			return;
		}

		if (mouseButton.Pressed && !IsMouseOverBackToTitleButton() && IsMouseOverIcon())
		{
			_dragging = true;
			_dragOffset = _icon.GlobalPosition - GetGlobalMousePosition();
			return;
		}

		if (!mouseButton.Pressed)
		{
			_dragging = false;
		}
	}

	public override void _Process(double delta)
	{
		UpdateGoalFrameLayoutIfNeeded();

		if (_dragging)
		{
			_icon.GlobalPosition = GetGlobalMousePosition() + _dragOffset;
		}

		_icon.Scale = (!_dragging && IsMouseOverIcon())
			? Vector2.One * HoverScale
			: Vector2.One;

		if (!_levelCleared && !_gameOverTriggered && IsIconTouchingDangerFrame())
		{
			TriggerGameOver();
			return;
		}

		if (!_levelCleared)
		{
			UpdateGoalProgress(delta);
		}
	}

	private bool IsMouseOverIcon()
	{
		if (_icon.Texture == null)
		{
			return false;
		}

		Vector2 localMousePosition = _icon.ToLocal(GetGlobalMousePosition());
		return _icon.GetRect().HasPoint(localMousePosition);
	}

	private bool IsMouseOverBackToTitleButton()
	{
		return _backToTitleButton.GetGlobalRect().HasPoint(GetViewport().GetMousePosition());
	}

	private void OnBackToTitleButtonPressed()
	{
		_dragging = false;

		if (GameManager.Instance != null)
		{
			GameManager.Instance.GoToMainMenu();
			return;
		}

		GetTree().ChangeSceneToFile(MainMenuScenePath);
	}

	private void UpdateGoalFrameLayoutIfNeeded()
	{
		Vector2 viewportSize = GetViewportRect().Size;
		if (!viewportSize.IsEqualApprox(_lastViewportSize))
		{
			UpdateGoalFrameLayout();
		}
	}

	private void UpdateGoalFrameLayout()
	{
		Vector2 viewportSize = GetViewportRect().Size;
		Vector2 goalSize = GetGoalFrameSize();
		Vector2 goalPosition = (viewportSize - goalSize) * 0.5f;

		_lastViewportSize = viewportSize;
		_goalRect = new Rect2(goalPosition, goalSize);
		_goalFrame.Position = goalPosition;
		_goalFrame.Size = goalSize;

		SetControlRect(_goalTop, Vector2.Zero, new Vector2(goalSize.X, GoalFrameThickness));
		SetControlRect(_goalBottom, new Vector2(0, goalSize.Y - GoalFrameThickness), new Vector2(goalSize.X, GoalFrameThickness));
		SetControlRect(_goalLeft, Vector2.Zero, new Vector2(GoalFrameThickness, goalSize.Y));
		SetControlRect(_goalRight, new Vector2(goalSize.X - GoalFrameThickness, 0), new Vector2(GoalFrameThickness, goalSize.Y));
		SetControlRect(_goalTimer, goalSize + Vector2.One * GoalTimerGap, GoalTimerSize);
	}

	private Vector2 GetGoalFrameSize()
	{
		Vector2 iconSize = _icon.Texture?.GetSize() ?? new Vector2(128, 128);
		float goalSizeMultiplier = GameManager.Instance?.GoalSizeMultiplier ?? GameManager.DefaultGoalSizeMultiplier;
		return iconSize * goalSizeMultiplier + Vector2.One * GoalPadding;
	}

	private static void SetControlRect(Control control, Vector2 position, Vector2 size)
	{
		control.Position = position;
		control.Size = size;
	}

	private void UpdateGoalProgress(double delta)
	{
		if (IsIconInsideGoal())
		{
			SetGoalCountdownActive(true);
			_goalHoldTimer += delta;
			UpdateGoalCountdownDisplay();

			if (_goalHoldTimer >= GoalHoldDuration)
			{
				ShowLevelClearDialog();
			}

			return;
		}

		ResetGoalCountdown();
	}

	private bool IsIconInsideGoal()
	{
		Rect2 iconRect = GetIconGlobalRect();

		return iconRect.Position.X >= _goalRect.Position.X &&
			iconRect.Position.Y >= _goalRect.Position.Y &&
			iconRect.Position.X + iconRect.Size.X <= _goalRect.Position.X + _goalRect.Size.X &&
			iconRect.Position.Y + iconRect.Size.Y <= _goalRect.Position.Y + _goalRect.Size.Y;
	}

	private bool IsIconTouchingDangerFrame()
	{
		Rect2 iconRect = GetIconGlobalRect();
		Vector2 viewportSize = GetViewportRect().Size;

		return iconRect.Position.X <= DangerFrameThickness ||
			iconRect.Position.Y <= DangerFrameThickness ||
			iconRect.Position.X + iconRect.Size.X >= viewportSize.X - DangerFrameThickness ||
			iconRect.Position.Y + iconRect.Size.Y >= viewportSize.Y - DangerFrameThickness;
	}

	private Rect2 GetIconGlobalRect()
	{
		Rect2 localRect = _icon.GetRect();
		Vector2 topLeft = _icon.ToGlobal(localRect.Position);
		Vector2 topRight = _icon.ToGlobal(localRect.Position + new Vector2(localRect.Size.X, 0));
		Vector2 bottomLeft = _icon.ToGlobal(localRect.Position + new Vector2(0, localRect.Size.Y));
		Vector2 bottomRight = _icon.ToGlobal(localRect.Position + localRect.Size);

		float minX = Mathf.Min(Mathf.Min(topLeft.X, topRight.X), Mathf.Min(bottomLeft.X, bottomRight.X));
		float minY = Mathf.Min(Mathf.Min(topLeft.Y, topRight.Y), Mathf.Min(bottomLeft.Y, bottomRight.Y));
		float maxX = Mathf.Max(Mathf.Max(topLeft.X, topRight.X), Mathf.Max(bottomLeft.X, bottomRight.X));
		float maxY = Mathf.Max(Mathf.Max(topLeft.Y, topRight.Y), Mathf.Max(bottomLeft.Y, bottomRight.Y));

		return new Rect2(minX, minY, maxX - minX, maxY - minY);
	}

	private void TriggerGameOver()
	{
		_gameOverTriggered = true;
		_dragging = false;

		if (GameManager.Instance != null)
		{
			GameManager.Instance.ShowGameOver();
			return;
		}

		GetTree().ChangeSceneToFile(GameOverScenePath);
	}

	private void ShowLevelClearDialog()
	{
		_levelCleared = true;
		_dragging = false;
		ResetGoalCountdown();
		_winOverlay.Visible = true;
	}

	private void ResetGoalCountdown()
	{
		_goalHoldTimer = 0;
		_goalTimer.RemainingRatio = 1.0f;
		_goalTimerLabel.Text = $"{(int)GoalHoldDuration}";
		SetGoalCountdownActive(false);
	}

	private void UpdateGoalCountdownDisplay()
	{
		float remainingSeconds = Mathf.Max(0.0f, (float)(GoalHoldDuration - _goalHoldTimer));
		_goalTimer.RemainingRatio = remainingSeconds / (float)GoalHoldDuration;
		_goalTimerLabel.Text = $"{Mathf.CeilToInt(remainingSeconds)}";
	}

	private void SetGoalCountdownActive(bool active)
	{
		if (_goalCountdownActive == active)
		{
			return;
		}

		_goalCountdownActive = active;
		_goalTimer.Visible = active;
		SetGoalFrameColor(active ? GoalActiveColor : GoalIdleColor);
	}

	private void SetGoalFrameColor(Color color)
	{
		_goalTop.Color = color;
		_goalBottom.Color = color;
		_goalLeft.Color = color;
		_goalRight.Color = color;
	}
}
