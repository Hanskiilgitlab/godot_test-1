using Godot;

public partial class GameOver : Control
{
	private const string MainMenuScenePath = "res://MainMenu.tscn";

	private Label _countLabel;
	private Button _backToTitleButton;

	public override void _Ready()
	{
		_countLabel = GetNode<Label>("CenterContainer/Content/CountLabel");
		_backToTitleButton = GetNode<Button>("CenterContainer/Content/BackToTitleButton");
		_backToTitleButton.Pressed += OnBackToTitleButtonPressed;

		int gameOverCount = GameManager.Instance != null
			? GameManager.Instance.GameOverCount
			: 0;

		_countLabel.Text = $"Game Over Count: {gameOverCount}";
	}

	public override void _ExitTree()
	{
		if (_backToTitleButton != null)
		{
			_backToTitleButton.Pressed -= OnBackToTitleButtonPressed;
		}
	}

	private void OnBackToTitleButtonPressed()
	{
		if (GameManager.Instance != null)
		{
			GameManager.Instance.GoToMainMenu();
			return;
		}

		GetTree().ChangeSceneToFile(MainMenuScenePath);
	}
}
