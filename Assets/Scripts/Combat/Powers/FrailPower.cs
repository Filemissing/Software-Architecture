public class FrailPower : Power
{
    const float BLOCK_MULTIPLIER = 0.75f;

    public override string Title => "Frail";
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string Description => $"Gain 25% less block from cards for {Amount} turns.";

    public override float ModifyBlockMultiplicative(Combatant target) => target == Owner ? BLOCK_MULTIPLIER : 1;

    public override void AtEndOfTurn(CombatState state) => AddAmount(-1);
}
