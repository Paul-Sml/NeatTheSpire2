using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace NeatTheSpire2.NeatTheSpire2Code.Relics;

[Pool(typeof(IroncladRelicPool))]
public class BloodyClaws() : NeatTheSpire2Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShowCounter => CombatManager.Instance.IsInProgress;
    
    public override int DisplayAmount => (int)_damageReceivedThisTurn;

    private decimal _damageReceivedThisTurn;
    private decimal DamageReceivedThisTurn
    {
        get
        {
            return _damageReceivedThisTurn;
        }
        set
        {
            AssertMutable();
            _damageReceivedThisTurn = value;
        }
    }
    
    public override Task AfterModifyingHpLostAfterOsty()
    {
        Flash();
        return Task.CompletedTask;
    }

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (!CombatManager.Instance.IsInProgress)
        {
            return Task.CompletedTask;
        }
        if (target != base.Owner.Creature)
        {
            return Task.CompletedTask;
        }
        DamageReceivedThisTurn += (decimal)result.UnblockedDamage;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player)
        {
            return Task.CompletedTask;
        }
        DamageReceivedThisTurn = 0m;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
    

    public override async Task AfterCombatVictoryEarly(CombatRoom _)
    {
        if (!base.Owner.Creature.IsDead)
        {
            Creature creature = base.Owner.Creature;
            if (DamageReceivedThisTurn > 0)
            {
                Flash();
                await CreatureCmd.Heal(creature, DamageReceivedThisTurn * 2);
            }
        }
    }
}