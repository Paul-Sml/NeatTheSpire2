using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using MegaCrit.Sts2.Core.ValueProps;
using NeatTheSpire2.NeatTheSpire2Code.Cards;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Ironclad;

[Pool(typeof(IroncladCardPool))]
public class FlameBlow() : NeatTheSpire2Card(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    public override int MaxUpgradeLevel => 3;

    private const string UPGRADES = "Upgrades_left";
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(4m, ValueProp.Move),
        new CardsVar(1),
        new RepeatVar(2),
        new DynamicVar(UPGRADES, MaxUpgradeLevel)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this).Targeting(cardPlay.Target)
            .WithHitCount(base.DynamicVars.Repeat.IntValue)
            .WithHitFx("vfx/vfx_molten_fist", null, "blunt_attack.mp3")
            .Execute(choiceContext);
        await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.BaseValue, base.Owner);
    }

    protected override void OnUpgrade()
    {
        if (DynamicVars[UPGRADES].IntValue == 3)
        {
            DynamicVars.Cards.UpgradeValueBy(1);
        }
        if (DynamicVars[UPGRADES].IntValue == 2)
        {
            DynamicVars.Damage.UpgradeValueBy(2m);
        }
        if (DynamicVars[UPGRADES].IntValue == 1)
        {
            DynamicVars.Repeat.UpgradeValueBy(1);
        }
        DynamicVars[UPGRADES].UpgradeValueBy(-1);
    }
    
    
}