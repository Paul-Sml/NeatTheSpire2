using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;

namespace NeatTheSpire2.NeatTheSpire2Code.Powers;

public class UrchinCloakPower : CustomTemporaryPowerModel
{
    protected override bool UntilEndOfOtherSideTurn => true;

    protected override Func<PlayerChoiceContext, Creature, decimal, Creature?, CardModel?, bool, Task> ApplyPowerFunc
        => (context, creature, amount, applier, cardSource, _)
            => CommonActions.Apply<ThornsPower>(creature, cardSource, amount, true);
    public override PowerModel InternallyAppliedPower => ModelDb.Power<ThornsPower>();
    public override AbstractModel OriginModel => (AbstractModel) ModelDb.Card<UrchinCloak>();
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<UrchinCloak>()];
}