using Godot;

public partial class MainMenu : Control
{
	private const string GameScenePath = "res://node_2d.tscn";

	private Button _startButton;
	private Button _optionsButton;
	private Button _closeOptionsButton;
	private Control _optionsCanvas;
	private HSlider _goalSizeSlider;
	private SpinBox _goalSizeInput;
	private bool _syncingGoalSizeControls;

	public override void _Ready()
	{
		_startButton = GetNode<Button>("CenterContainer/MenuContent/StartButton");
		_optionsButton = GetNode<Button>("CenterContainer/MenuContent/OptionsButton");
		_closeOptionsButton = GetNode<Button>("OptionsCanvas/Panel/Content/CloseButton");
		_optionsCanvas = GetNode<Control>("OptionsCanvas");
		_goalSizeSlider = GetNode<HSlider>("OptionsCanvas/Panel/Content/GoalSizeControls/GoalSizeSlider");
		_goalSizeInput = GetNode<SpinBox>("OptionsCanvas/Panel/Content/GoalSizeControls/GoalSizeInput");

		_startButton.Pressed += OnStartButtonPressed;
		_optionsButton.Pressed += OnOptionsButtonPressed;
		_closeOptionsButton.Pressed += OnCloseOptionsButtonPressed;
		_goalSizeSlider.ValueChanged += OnGoalSizeChanged;
		_goalSizeInput.ValueChanged += OnGoalSizeChanged;

		SyncGoalSizeControls(GetCurrentGoalSizeMultiplier());
	}

	public override void _ExitTree()
	{
		if (_startButton != null)
		{
			_startButton.Pressed -= OnStartButtonPressed;
		}

		if (_optionsButton != null)
		{
			_optionsButton.Pressed -= OnOptionsButtonPressed;
		}

		if (_closeOptionsButton != null)
		{
			_closeOptionsButton.Pressed -= OnCloseOptionsButtonPressed;
		}

		if (_goalSizeSlider != null)
		{
			_goalSizeSlider.ValueChanged -= OnGoalSizeChanged;
		}

		if (_goalSizeInput != null)
		{
			_goalSizeInput.ValueChanged -= OnGoalSizeChanged;
		}
	}

	private void OnStartButtonPressed()
	{
		if (GameManager.Instance != null)
		{
			GameManager.Instance.StartGame();
			return;
		}

		GetTree().ChangeSceneToFile(GameScenePath);
	}

	private void OnOptionsButtonPressed()
	{
		_optionsCanvas.Visible = true;
		SyncGoalSizeControls(GetCurrentGoalSizeMultiplier());
	}

	private void OnCloseOptionsButtonPressed()
	{
		_optionsCanvas.Visible = false;
	}

	private void OnGoalSizeChanged(double value)
	{
		if (_syncingGoalSizeControls)
		{
			return;
		}

		GameManager.Instance?.SetGoalSizeMultiplier(value);
		SyncGoalSizeControls(GetCurrentGoalSizeMultiplier());
	}

	private float GetCurrentGoalSizeMultiplier()
	{
		return GameManager.Instance?.GoalSizeMultiplier ?? GameManager.DefaultGoalSizeMultiplier;
	}

	private void SyncGoalSizeControls(float value)
	{
		_syncingGoalSizeControls = true;
		_goalSizeSlider.Value = value;
		_goalSizeInput.Value = value;
		_syncingGoalSizeControls = false;
	}
}
