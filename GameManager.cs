using Godot;

public enum GameState
{
	/// <summary>The title/menu screen is active.</summary>
	MainMenu,

	/// <summary>The main gameplay scene is active.</summary>
	Playing,

	/// <summary>The game over screen is active.</summary>
	GameOver
}

/// <summary>
/// Global game flow and shared gameplay settings.
/// Registered as a Godot AutoLoad singleton in project.godot.
/// </summary>
public partial class GameManager : Node
{
	/// <summary>Default goal frame scale used by the options menu.</summary>
	public const float DefaultGoalSizeMultiplier = 1.1f;

	/// <summary>Smallest allowed goal frame scale.</summary>
	public const float MinGoalSizeMultiplier = 1.01f;

	/// <summary>Largest allowed goal frame scale.</summary>
	public const float MaxGoalSizeMultiplier = 2.0f;

	/// <summary>Scene path for the title/menu screen.</summary>
	private const string MainMenuScenePath = "res://MainMenu.tscn";

	/// <summary>Scene path for the main gameplay screen.</summary>
	private const string GameScenePath = "res://node_2d.tscn";

	/// <summary>Scene path for the game over screen.</summary>
	private const string GameOverScenePath = "res://GameOver.tscn";

	/// <summary>Active GameManager singleton instance.</summary>
	public static GameManager Instance { get; private set; }

	/// <summary>Current high-level game flow state.</summary>
	public GameState CurrentState { get; private set; } = GameState.MainMenu;

	/// <summary>Number of times the player has entered the game over screen.</summary>
	public int GameOverCount { get; private set; }

	/// <summary>Player-configurable goal frame scale multiplier.</summary>
	public float GoalSizeMultiplier { get; private set; } = DefaultGoalSizeMultiplier;

	/// <summary>Assigns the singleton instance before child scenes start using it.</summary>
	public override void _EnterTree()
	{
		Instance = this;
	}

	/// <summary>Logs the initial manager state for quick runtime checks.</summary>
	public override void _Ready()
	{
		GD.Print($"GameManager ready. Current state: {CurrentState}");
	}

	/// <summary>Clears the singleton reference when this node leaves the tree.</summary>
	public override void _ExitTree()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	/// <summary>Switches to the title/menu screen.</summary>
	public void GoToMainMenu()
	{
		ChangeState(GameState.MainMenu);
	}

	/// <summary>Switches to the main gameplay screen.</summary>
	public void StartGame()
	{
		ChangeState(GameState.Playing);
	}

	/// <summary>Records a game over and switches to the game over screen.</summary>
	public void ShowGameOver()
	{
		GameOverCount++;
		ChangeState(GameState.GameOver);
	}

	/// <summary>Closes the running Godot application.</summary>
	public void QuitGame()
	{
		GetTree().Quit();
	}

	/// <summary>Updates the goal frame scale while clamping it to the supported range.</summary>
	public void SetGoalSizeMultiplier(double value)
	{
		GoalSizeMultiplier = Mathf.Clamp((float)value, MinGoalSizeMultiplier, MaxGoalSizeMultiplier);
	}

	/// <summary>Updates the flow state and loads the scene assigned to it.</summary>
	public void ChangeState(GameState nextState)
	{
		CurrentState = nextState;

		string scenePath = GetScenePath(nextState);
		if (!ResourceLoader.Exists(scenePath))
		{
			GD.PushWarning($"Scene for state {nextState} does not exist yet: {scenePath}");
			return;
		}

		Error error = GetTree().ChangeSceneToFile(scenePath);
		if (error != Error.Ok)
		{
			GD.PushError($"Failed to change scene to {scenePath}. Error: {error}");
		}
	}

	/// <summary>Returns the scene path that belongs to the requested flow state.</summary>
	private static string GetScenePath(GameState state)
	{
		return state switch
		{
			GameState.MainMenu => MainMenuScenePath,
			GameState.Playing => GameScenePath,
			GameState.GameOver => GameOverScenePath,
			_ => GameScenePath
		};
	}
}
