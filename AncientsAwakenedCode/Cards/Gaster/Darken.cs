using AncientsAwakened.AncientsAwakenedCode.Pools.Gaster;
using AncientsAwakened.AncientsAwakenedCode.Powers.Gaster;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace AncientsAwakened.AncientsAwakenedCode.Cards.Gaster;

[Pool(typeof(EventCardPool))]
public sealed class Darken() : AncientsAwakenedCard(1,
    CardType.Power, CardRarity.Token, TargetType.Self)
{
    public override CardPoolModel VisualCardPool => ModelDb.CardPool<ShadowPool>();
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DarkenPower>(5M)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<DarkenPower>(choiceContext, Owner.Creature, DynamicVars.Power<DarkenPower>().BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Power<DarkenPower>().UpgradeValueBy(2M);
}