using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using NeatTheSpire2.NeatTheSpire2Code.Orbs;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Defect;

[Pool(typeof(DefectCardPool))]
public class Polarization() : NeatTheSpire2Card(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        HoverTipFactory.Static(StaticHoverTip.Channeling),
        HoverTipFactory.FromOrb<MagneticOrb>()
    };
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        await OrbCmd.Channel<MagneticOrb>(choiceContext, base.Owner);
        if (IsUpgraded)
        {
            List<OrbModel> allOrbs = base.Owner.PlayerCombatState.OrbQueue.Orbs.ToList();
            HashSet<OrbModel> neighbors = new HashSet<OrbModel>();

            foreach (OrbModel orb in allOrbs.Where(o => o is MagneticOrb))
            {
                int i = allOrbs.IndexOf(orb);

                if (i > 0) neighbors.Add(allOrbs[i - 1]);
                if (i < allOrbs.Count - 1) neighbors.Add(allOrbs[i + 1]);
            }

            foreach (OrbModel neighbor in neighbors)
            {
                await OrbCmd.Passive(choiceContext, neighbor, (Creature)null);
                await Cmd.Wait(0.25f);
            }
        }

    }

    protected override void OnUpgrade()
    {

    }
}