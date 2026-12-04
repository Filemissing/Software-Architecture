public class ArtifactPower : Power
{
    public override string Title => "Artifact";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string Description => $"Negates the next {Amount} debuffs.";

    public override bool ShouldReceivePower(Power power)
    {
        if (power.Type != PowerType.Debuff) return true;

        AddAmount(-1);
        return false;
    }
}
