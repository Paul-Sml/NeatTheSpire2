// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using NeatTheSpire2.NeatTheSpire2Code.Cards;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;
//
// [Pool(typeof(SilentCardPool))]
// public class StartingBlock() : NeatTheSpire2Card(0,
//     CardType.Skill, CardRarity.Common,
//     TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         
//     }
//
//     protected override void OnUpgrade()
//     {
//
//     }
// }