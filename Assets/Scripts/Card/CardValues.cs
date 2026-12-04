public struct DamageValue
{
    public int BaseValue;

    public DamageValue(int baseValue) => BaseValue = baseValue;

    public int Calculate(CardPreviewContext context) => context.state == null ? BaseValue : context.state.player.CalculateDamage(context.target, BaseValue);

    public void Deal(CombatState state, Combatant target) => state.player.DealDamage(target, BaseValue);

    public string Format(CardPreviewContext context) => CardText.Colorize(Calculate(context), BaseValue);
}

public struct BlockValue
{
    public int BaseValue;

    public BlockValue(int baseValue) => BaseValue = baseValue;

    public int Calculate(CardPreviewContext context) => context.state == null ? BaseValue : context.state.player.CalculateBlock(BaseValue);

    public void Gain(CombatState state) => state.player.GainBlock(state.player.CalculateBlock(BaseValue));

    public string Format(CardPreviewContext context) => CardText.Colorize(Calculate(context), BaseValue);
}

public static class CardText
{
    const string BETTER_COLOR = "#7CFC00";
    const string WORSE_COLOR = "#FF6B6B";

    public static string Colorize(int value, int baseValue, bool higherIsBetter = true)
    {
        if (value == baseValue) return value.ToString();

        bool better = higherIsBetter ? value > baseValue : value < baseValue;
        return $"<color={(better ? BETTER_COLOR : WORSE_COLOR)}>{value}</color>";
    }
}
