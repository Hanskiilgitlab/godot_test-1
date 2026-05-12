using Godot;

public partial class GoalTimerView : Control
{
	private const float RingWidth = 5.0f;
	private const int ArcPointCount = 48;

	private float _remainingRatio = 1.0f;

	public float RemainingRatio
	{
		get => _remainingRatio;
		set
		{
			_remainingRatio = Mathf.Clamp(value, 0.0f, 1.0f);
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		float radius = Mathf.Min(Size.X, Size.Y) * 0.5f - RingWidth;
		Vector2 center = Size * 0.5f;
		float startAngle = -Mathf.Pi * 0.5f;
		float endAngle = startAngle + Mathf.Tau * RemainingRatio;

		DrawCircle(center, radius, new Color(1, 1, 1, 0.92f));
		DrawArc(center, radius, 0, Mathf.Tau, ArcPointCount, new Color(0.2f, 0.2f, 0.2f, 0.25f), RingWidth, true);
		DrawArc(center, radius, startAngle, endAngle, ArcPointCount, new Color(0.7f, 1, 0, 1), RingWidth, true);
	}
}
