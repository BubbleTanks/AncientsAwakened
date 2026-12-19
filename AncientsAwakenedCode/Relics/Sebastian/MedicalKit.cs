using AncientsAwakened.AncientsAwakenedCode.Potions.Sebastian;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace AncientsAwakened.AncientsAwakenedCode.Relics.Sebastian;

[Pool(typeof(EventRelicPool))]
public sealed class MedicalKit : AncientsAwakenedRelic
{
    private const string _combatsKey = "Combats";
    private int _combatsSeen;
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new("PotionSlots", 1M), new(_combatsKey, 3M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPotion<NeloprephineVial>()];

    public override int DisplayAmount => CombatsSeen % DynamicVars[_combatsKey].IntValue;

    public override bool ShowCounter => true;

    [SavedProperty]
    private int CombatsSeen
    {
        get => _combatsSeen;
        set
        {
            AssertMutable();
            _combatsSeen = value;
            InvokeDisplayAmountChanged();
        }
    }
    
    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (room.Encounter.RoomType != RoomType.Monster)
            return;
        ++CombatsSeen;
        if (CombatsSeen % DynamicVars[_combatsKey].IntValue != 0)
            return;
        var originalSlotCount = Owner.MaxPotionCount;
        Flash();
        await PlayerCmd.GainMaxPotionCount(DynamicVars["PotionSlots"].IntValue, Owner);
        await PotionCmd.TryToProcure(ModelDb.Potion<NeloprephineVial>().ToMutable(), Owner, originalSlotCount);
    }
}