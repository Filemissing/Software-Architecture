public class PlatedArmorPower : Power
{
    public override string Title => "Plated Armor";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string Description => $"Gain {Amount} block at the end of your turn. Attack damage that gets through reduces it by 1.";

    public override void OnApplied() => EventBus<DamageReceived>.onEvent += OnDamageReceived;
    public override void OnRemoved() => EventBus<DamageReceived>.onEvent -= OnDamageReceived;

    public override void AtEndOfTurn(CombatState state) => Owner.GainBlock(Amount);

    void OnDamageReceived(DamageReceived damage)
    {
        if (damage.target != Owner || damage.hpLost <= 0 || damage.dealer == null || damage.dealer == Owner) return;

        AddAmount(-1);
    }
}
