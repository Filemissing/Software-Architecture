public class StrengthPower : Power
{
    public override string Title => "Strength";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string Description => $"Attacks deal {Amount} additional damage.";

    public override int ModifyDamageAdditive(Combatant dealer, Combatant target) => dealer == Owner ? Amount : 0;
}
