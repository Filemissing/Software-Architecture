public class Defend : CombatCard
{
    BlockValue block = new(5);

    public Defend() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) { }

    public override string Title => "Defend";
    public override string GetDescription(CardPreviewContext context) => $"Gain {block.Format(context)} block";

    protected override void OnPlay(CombatState state, CardPlay play)
    {
        block.Gain(state);
    }
}
