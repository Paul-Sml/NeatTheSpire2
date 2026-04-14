// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.HoverTips;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MegaCrit.Sts2.Core.ValueProps;
// using NeatTheSpire2.NeatTheSpire2Code.Powers;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Defect;
//
// [Pool(typeof(DefectCardPool))]
// public class Deconstruct() : NeatTheSpire2Card(2,
//     CardType.Attack, CardRarity.Rare,
//     TargetType.AnyEnemy)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(40m, ValueProp.Move), new EnergyVar(2)];
//     protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ArtifactPower>()];
//     
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay cardPlay)
//     {
//         ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
//         await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
//         if (cardPlay.Target.HasPower<ArtifactPower>())
//         {
//             await PowerCmd.Remove<ArtifactPower>(cardPlay.Target);
//         }
//         await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).Targeting(cardPlay.Target)
//              .WithHitFx("vfx/vfx_heavy_blunt", null, "heavy_attack.mp3")
//              .WithHitVfxSpawnedAtBase()
//              .Execute(choiceContext);
//         await PowerCmd.Apply<LoseEnergyNextTurnPower>(base.Owner.Creature, base.DynamicVars.Energy.BaseValue, base.Owner.Creature, this);
//     }
//
//     protected override void OnUpgrade()
//     {
//         base.DynamicVars.Damage.UpgradeValueBy(10m);
//     }
// }