using AncientsAwakened.AncientsAwakenedCode.Relics.Gaster;
using AncientsAwakened.AncientsAwakenedCode.Relics.Sebastian;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Blitz;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.TestSupport;

namespace AncientsAwakened.AncientsAwakenedCode.Ancients;

public class GasterAncient : AncientsAwakenedAncient
{
    protected override OptionPools MakeOptionPools =>

        new(
            MakePool(
                AncientOption<BrokenRaincatcher>(),
                AncientOption<CoreTablet>(),
                AncientOption<RingingPhone>(),
                AncientOption<ShatteredHand>(),
                AncientOption<TwistedCoin>(),
                AncientOption<ErodedOnyx>(),
                AncientOption<ThoughtFibers>(),
                AncientOption<BlackKnife>(),
                AncientOption<DarkSpark>(),
                AncientOption<DyingFicus>(),
                AncientOption<SnowFeather>()
            ),
            MakePool(
                AncientOption<ReclaimedQuiche>(),
                AncientOption<StrangeKey>(),
                AncientOption<MeltingCandle>(),
                AncientOption<ShadowCrystal>(1, relic =>
                {
                    if (Owner != null)
                        relic.SetupForPlayer(Owner);
                    return relic;
                })
            ));

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        if (Owner.RunState.RunModels.OfType<BlitzRunModel>().Any())
        {
            return [new EventOption(this, OnBlitzOptionSelected,
                new LocString("ascension", "ANCIENTSAWAKENED-BLITZ.GASTER.title"),
                new LocString("ascension", "ANCIENTSAWAKENED-BLITZ.GASTER.description"), "BLITZ",
                [])];
        }

        return base.GenerateInitialOptions();
    }

    private async Task OnBlitzOptionSelected()
    {
        await GiveBlitzRewards(Owner);
        SetEventFinished(L10NLookup(Id.Entry + ".pages.DONE.description"));
    }

    private static async Task GiveBlitzRewards(Player player)
    {
        var randomBundles = GenerateRandomBundles(player, player.PlayerRng.Rewards);
        var bundles = randomBundles.Select(item => item.Select(c => player.RunState.CreateCard(c, player)).ToList()).Cast<IReadOnlyList<CardModel>>().ToList();
        foreach (var card in await CardSelectCmd.FromChooseABundleScreen(player, bundles))
        {
            await CardPileCmd.Add(card, PileType.Deck);
        }
    }

    private static List<IReadOnlyList<CardModel>> GenerateRandomBundles(Player player, Rng rng)
    {
        var cardPool = GetCardPool(player.Character);
        
        var options = Hook.ModifyCardRewardCreationOptions(player.RunState, player, CardCreationOptions.ForNonCombatWithDefaultOdds([cardPool], _ => true));
        var uncommonOptions = Hook.ModifyCardRewardCreationOptions(player.RunState, player, CardCreationOptions.ForNonCombatWithDefaultOdds([cardPool], c => c.Rarity is CardRarity.Uncommon or CardRarity.Rare).WithFlags(CardCreationFlags.NoRarityModification));
        
        var bundles = new List<IReadOnlyList<CardModel>>();
        var usedCardIds = new HashSet<CardModel>();
        for (var num = 0; num < 5; num++)
        {
            if (rng.NextInt(100) < 1)
            {
                CardModel[]? cardBundle = player.Character switch
                {
                    Defect => [ModelDb.Card<Claw>(), ModelDb.Card<Claw>(), ModelDb.Card<Claw>()],
                    Ironclad => [ModelDb.Card<PerfectedStrike>(), ModelDb.Card<PerfectedStrike>(), ModelDb.Card<PerfectedStrike>()],
                    Silent => [ModelDb.Card<GrandFinale>(), ModelDb.Card<GrandFinale>(), ModelDb.Card<GrandFinale>()],
                    Necrobinder => [ModelDb.Card<Sacrifice>(), ModelDb.Card<Sacrifice>(), ModelDb.Card<Sacrifice>()],
                    Regent => [ModelDb.Card<Begone>(), ModelDb.Card<Charge>(), ModelDb.Card<Guards>()],
                    Fool => [ModelDb.Card<Sadness>(), ModelDb.Card<Sadness>(), ModelDb.Card<MythicForm>()],
                    _ => null
                };

                if (cardBundle != null)
                {
                    bundles.Add(cardBundle);
                    continue;
                }
            }
            
            var bundle = new List<CardModel>();
            
            var cardModel2 = CardFactory.CreateForReward(player, usedCardIds, uncommonOptions).CanonicalInstance;
            bundle.Add(cardModel2);
            usedCardIds.Add(cardModel2);
            
            for (var num2 = 0; num2 < 2; num2++)
            {
                var cardModel = CardFactory.CreateForReward(player, usedCardIds, options).CanonicalInstance;
                bundle.Add(cardModel);
                usedCardIds.Add(cardModel);
            }
            
            bundles.Add(bundle.OrderByDescending(c => c.Rarity).ToList());
        }
        return bundles;
    }

    private static CardPoolModel GetCardPool(CharacterModel character)
    {
        return TestMode.IsOn && character is Deprived ? ModelDb.Character<Ironclad>().CardPool : character.CardPool;
    }

    public override Color ButtonColor => new("16161D");

    public override Color DialogueColor => new("0D0D11");

    public override bool IsValidForAct(ActModel act)
    {
        return act.ActNumber() == 1;
    }
}