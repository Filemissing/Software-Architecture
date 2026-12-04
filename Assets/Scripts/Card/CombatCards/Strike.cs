public class Strike : CombatCard
{
    int damage = 6;

    public Strike() : base(1, CardType.Attack, CardRarity.Basic, TargetType.Enemy) { }

    public override string Title => "Strike";
    public override string Description => $"Deal {damage} damage.";

    protected override void OnPlay(CombatState state, CardPlay play)
    {
        play.target.TakeDamage(damage);
    }
}
