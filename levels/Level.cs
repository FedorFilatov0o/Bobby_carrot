using Godot;

public partial class Level : Node2D
{
	[Signal]
	public delegate void CarrotCountChangedEventHandler(int count);
    [Signal]
    public delegate void CompletedEventHandler();

	public int RemainingCarrots { get; private set; }
	private Finish _finish;
    private Bobby _bobby;

	public override void _Ready()
	{
		Node2D carrots = GetNode<Node2D>("Objects/Carrots");
		_finish = GetNode<Finish>("Objects/Finish");
		_bobby = GetNode<Bobby>("Bobby");

        _finish.Reached += _bobby.Fade;
        _bobby.Faded += OnBobbyFaded;

		foreach (Node child in carrots.GetChildren())
		{
			if (child is Carrot carrot)
			{
				RemainingCarrots++;
				carrot.Collected += OnCarrotCollected;
			}
		}
	}

    private void OnCarrotCollected()
    {
        RemainingCarrots--;

        EmitSignal(SignalName.CarrotCountChanged, RemainingCarrots);

		if (RemainingCarrots == 0)
		{
			_finish.Activate();
		}
    }

	private void OnBobbyFaded()
    {
        GD.Print("Level completed");

        EmitSignal(SignalName.Completed);
    }
}