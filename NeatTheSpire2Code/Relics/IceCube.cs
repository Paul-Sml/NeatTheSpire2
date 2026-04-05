using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.RelicPools;
using NeatTheSpire2.NeatTheSpire2Code.Enchants;

namespace NeatTheSpire2.NeatTheSpire2Code.Relics;

[Pool(typeof(SilentRelicPool))]
public class IceCube() : NeatTheSpire2Relic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<SlipperyEnchant>();

    public override async Task AfterObtained()
    {
        CardSelectorPrefs prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        SlipperyEnchant canonicalMomentum = ModelDb.Enchantment<SlipperyEnchant>();
        foreach (CardModel item in await CardSelectCmd.FromDeckForEnchantment(base.Owner, canonicalMomentum, 1, prefs))
        {
            CardCmd.Enchant(canonicalMomentum.ToMutable(), item, 1m);
            CardCmd.Preview(item);
        }
    }
}