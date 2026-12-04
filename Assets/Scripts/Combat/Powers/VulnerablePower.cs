public class VulnerablePower : Power
{
    const float DAMAGE_MULTIPLIER = 1.5f;

    public override string Title => "Vulnerable";
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string Description => $"Takes 50% more damage from attacks for {Amount} turns.";

    public override float ModifyDamageMultiplicative(Combatant dealer, Combatant target) => target == Owner ? DAMAGE_MULTIPLIER : 1;

    public override void AtEndOfTurn(CombatState state) => AddAmount(-1);
}
