public class Defend : CombatCard
{
    int block = 5;

    public Defend() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) { }

    public override string Title => "Defend";
    public override string Description => $"Gain {block} block.";

    protected override void OnPlay(CombatState state, CardPlay play)
    {
        play.target.GainBlock(block);
    }
}
