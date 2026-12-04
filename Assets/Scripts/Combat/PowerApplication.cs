using System;

public enum PowerTarget { Self, Player }

[Serializable]
public class PowerApplication
{
    [ClassName(typeof(Power))] public string power;
    public int amount = 1;
    public PowerTarget target;

    public void Apply(Combatant user, CombatState state)
    {
        Power instance = ClassLibrary<Power>.Create(power);
        if (instance == null) return;

        Combatant recipient = target == PowerTarget.Self ? user : state.player;
        recipient.ApplyPower(instance, amount);
    }
}
