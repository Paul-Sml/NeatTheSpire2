using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;

[Pool(typeof(SilentCardPool))]
public class DaggerFan() : NeatTheSpire2Card(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10m, ValueProp.Move)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Sly];
    
    private int _timesPlayedThisCombat;
    private int TimesPlayedThisCombat
    {
        get
        {
            return _timesPlayedThisCombat;
        }
        set
        {
            AssertMutable();
            _timesPlayedThisCombat = value;
        }
    }
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        SfxCmd.Play("event:/sfx/characters/silent/silent_dagger_spray");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).WithHitCount(2).FromCard(this)
            .TargetingAllOpponents(base.CombatState)
            .WithAttackerFx(() => NDaggerSprayFlurryVfx.Create(base.Owner.Creature, new Color("#b1ccca"), goingRight: true))
            .BeforeDamage(delegate
            {
                IReadOnlyList<Creature> hittableEnemies = base.CombatState.HittableEnemies;
                foreach (Creature item in hittableEnemies)
                {
                    NDaggerSprayImpactVfx child = NDaggerSprayImpactVfx.Create(item, new Color("#b1ccca"), goingRight: true);
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
                }
                return Task.CompletedTask;
            })
            .Execute(choiceContext);
        
        TimesPlayedThisCombat++;
        base.EnergyCost.AddThisCombat(-1);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(3m);
    }
}