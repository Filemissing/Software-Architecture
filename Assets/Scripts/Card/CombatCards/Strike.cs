public class Strike : CombatCard
{
    DamageValue damage = new(6);

    public Strike() : base(1, CardType.Attack, CardRarity.Basic, TargetType.Enemy) { }

    public override string Title => "Strike";
    public override string GetDescription(CardPreviewContext context) => $"Deal {damage.Format(context)} damage";

    protected override void OnPlay(CombatState state, CardPlay play)
    {
        damage.Deal(state, play.target);
    }
}
