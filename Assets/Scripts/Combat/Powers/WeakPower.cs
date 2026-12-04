public class WeakPower : Power
{
    const float DAMAGE_MULTIPLIER = 0.75f;

    public override string Title => "Weak";
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string Description => $"Deals 25% less damage with attacks for {Amount} turns.";

    public override float ModifyDamageMultiplicative(Combatant dealer, Combatant target) => dealer == Owner ? DAMAGE_MULTIPLIER : 1;

    public override void AtEndOfTurn(CombatState state) => AddAmount(-1);
}
