using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NeatTheSpire2.NeatTheSpire2Code.Cards;
using NeatTheSpire2.NeatTheSpire2Code.Powers;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;

[Pool(typeof(SilentCardPool))]
public class UrchinCloak() : NeatTheSpire2Card(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const string THORNS_POWER = "Thorns";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6m, ValueProp.Move), new DynamicVar(THORNS_POWER, 2m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ThornsPower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<UrchinCloakPower>(base.Owner.Creature, base.DynamicVars[THORNS_POWER].IntValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(1m);
        base.DynamicVars[THORNS_POWER].UpgradeValueBy(1m);
    }
}