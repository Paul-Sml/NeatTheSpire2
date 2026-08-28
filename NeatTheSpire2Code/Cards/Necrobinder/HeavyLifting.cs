using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.ValueProps;
using NeatTheSpire2.NeatTheSpire2Code.Cards;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Necrobinder;

[Pool(typeof(NecrobinderCardPool))]
public class HeavyLifting() : NeatTheSpire2Card(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new OstyDamageVar(9m, ValueProp.Move)
    ];
    
    protected override bool ShouldGlowRedInternal => base.Owner.IsOstyMissing;
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var ownerOsty = base.Owner.Osty;
            return ownerOsty != null && ownerOsty.CurrentHp > Owner.Creature.CurrentHp;
        }
    }

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.OstyAttack };
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (!Osty.CheckMissingWithAnim(base.Owner))
        {
            int hitCount = ((base.Owner.Osty.CurrentHp <= Owner.Creature.CurrentHp) ? 1 : 3);
            await DamageCmd.Attack(base.DynamicVars.OstyDamage.BaseValue).FromOsty(base.Owner.Osty, this)
                .Targeting(cardPlay.Target)
                .WithHitCount(hitCount)
                .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.OstyDamage.UpgradeValueBy(2m);
    }
}