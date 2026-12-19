using AncientsAwakened.AncientsAwakenedCode.Enchantments.Sebastian;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;

namespace AncientsAwakened.AncientsAwakenedCode.Relics.Sebastian;

[Pool(typeof(EventRelicPool))]
public sealed class SebbyCharm : AncientsAwakenedRelic
{
    private CardModel? _curseCard;
    
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), new StringVar("CurseName", CurseCard.Title)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..HoverTipFactory.FromEnchantment<Charmed>(), ..HoverTipFactory.FromCardWithCardHoverTips(CurseCard)];

    protected override bool RelicAllowedToSpawn(Player owner)
    {
        return owner.Deck.Cards.Any(ModelDb.Enchantment<Charmed>().CanEnchant);
    }
    
    private CardModel CurseCard => _curseCard ??= IsCanonical || Owner?.RunState.GameMode != GameMode.Blitz ? ModelDb.Card<Debt>() : ModelDb.Card<Injury>();

    public override async Task AfterObtained()
    {
        EnchantmentModel enchantment = ModelDb.Enchantment<Charmed>();
        var list = PileType.Deck.GetPile(Owner).Cards.Where(enchantment.CanEnchant).ToList();
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        var card = (await CardSelectCmd.FromDeckForEnchantment(list.UnstableShuffle(Owner.RunState.Rng.Niche).ToList(), enchantment, 1, prefs)).FirstOrDefault();
        if (card == null)
            return;
        CardCmd.Enchant<Charmed>(card, 1M);
        var child = NCardEnchantVfx.Create(card);
        if (child == null)
            return;
        NRun.Instance?.GlobalUi.CardPreviewContainer.AddChildSafely(child);
        await Cmd.Wait(0.75f);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(Owner.RunState.CreateCard<Debt>(Owner), PileType.Deck), 2f); 
        await Cmd.Wait(0.75f);
    }
    
}