// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using NeatTheSpire2.NeatTheSpire2Code.Cards;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Defect;
//
// [Pool(typeof(DefectCardPool))]
// public class Recursioner() : NeatTheSpire2Card(0,
//     CardType.Skill, CardRarity.Common,
//     TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [];
//     public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         if (base.Owner.PlayerCombatState.OrbQueue.Orbs.Count > 0)
//         {
//             await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
//             OrbModel orb = base.Owner.PlayerCombatState.OrbQueue.Orbs[0];
//             await OrbCmd.EvokeNext(choiceContext, base.Owner);
//             await Cmd.CustomScaledWait(0.1f, 0.25f);
//             await OrbCmd.Channel(choiceContext, orb, base.Owner);
//         }
//     }
//
//     protected override void OnUpgrade()
//     {
//         RemoveKeyword(CardKeyword.Exhaust);
//     }
// }