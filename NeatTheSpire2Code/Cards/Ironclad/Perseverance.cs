// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.HoverTips;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using MegaCrit.Sts2.Core.Models.Cards;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Ironclad;
//
// [Pool(typeof(IroncladCardPool))]
// public class Perseverance() : NeatTheSpire2Card(1,
//     CardType.Skill, CardRarity.Uncommon,
//     TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(12m, ValueProp.Move)];
//     protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Dazed>()];
//     
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay cardPlay)
//     {
//         await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
//         CardPileAddResult drawResult = await CardPileCmd.AddGeneratedCardToCombat(base.CombatState.CreateCard<Dazed>(base.Owner), PileType.Draw, addedByPlayer: true, CardPilePosition.Random);
//         CardPileAddResult discardResult = await CardPileCmd.AddGeneratedCardToCombat(base.CombatState.CreateCard<Dazed>(base.Owner), PileType.Discard, addedByPlayer: true);
//         await CardPileCmd.AddGeneratedCardToCombat(base.CombatState.CreateCard<Dazed>(base.Owner), PileType.Hand, addedByPlayer: true);
//         CardCmd.PreviewCardPileAdd([drawResult, discardResult]);
//     }
//
//     protected override void OnUpgrade()
//     {
//         base.DynamicVars.Block.UpgradeValueBy(5m);
//     }
// }