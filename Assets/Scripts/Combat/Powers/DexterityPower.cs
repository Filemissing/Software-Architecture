public class DexterityPower : Power
{
    public override string Title => "Dexterity";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string Description => $"Gain {Amount} additional block from cards.";

    public override int ModifyBlockAdditive(Combatant target) => target == Owner ? Amount : 0;
}
