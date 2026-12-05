using Godot;

public partial class HUD : CanvasLayer
{
    private Label _carrotCount;

    public override void _Ready()
    {
        _carrotCount = GetNode<Label>("CarrotCounter/Count");
    }

    public void SetCarrotCount(int count)
    {
        _carrotCount.Text = count.ToString();
    }
}