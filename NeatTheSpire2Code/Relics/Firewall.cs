using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace NeatTheSpire2.NeatTheSpire2Code.Relics;

[Pool(typeof(DefectRelicPool))]
public class Firewall() : NeatTheSpire2Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    
    private bool _usedThisCombat;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];
    
    public bool UsedThisCombat
    {
        get
        {
            return _usedThisCombat;
        }
        private set
        {
            if (_usedThisCombat != value)
            {
                AssertMutable();
                _usedThisCombat = value;
            }
        }
    }
    
    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (!UsedThisCombat && creator != null && card.Type == CardType.Status)
        {
            Flash();
            UsedThisCombat = true;
            CardCmd.Exhaust(null ,card);
        }
        return base.AfterCardGeneratedForCombat(card, creator);
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        UsedThisCombat = false;
        return Task.CompletedTask;
    }
}