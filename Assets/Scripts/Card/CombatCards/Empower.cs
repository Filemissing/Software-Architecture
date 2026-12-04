using UnityEngine;

public class Empower : CombatCard
{
    public Empower() : base(2, CardType.Power, CardRarity.Basic, TargetType.Self) { }
    public override string Title => "Empower";
    public override string GetDescription(CardPreviewContext context) => $"Gain 1 strength and 1 dexterity";

    protected override void OnPlay(CombatState state, CardPlay play)
    {
        play.target.ApplyPower<StrengthPower>(1);
        play.target.ApplyPower<DexterityPower>(1);
    }
}
