using UnityEngine;

public class Diminish : CombatCard
{
    public Diminish() : base(2, CardType.Skill, CardRarity.Basic, TargetType.Enemy) { }
    public override string Title => "Diminish";
    public override string GetDescription(CardPreviewContext context) => $"Apply 1 Weak and 1 Vulnerable to an enemy";

    protected override void OnPlay(CombatState state, CardPlay play)
    {
        play.target.ApplyPower<WeakPower>(1);
        play.target.ApplyPower<VulnerablePower>(1);
    }
}
