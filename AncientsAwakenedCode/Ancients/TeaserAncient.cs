using AncientsAwakened.AncientsAwakenedCode.Relics.Mithrix;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;

namespace AncientsAwakened.AncientsAwakenedCode.Ancients;

public class TeaserAncient : AncientsAwakenedAncient
{
    protected override OptionPools MakeOptionPools =>

        new(
            MakePool(
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>()
            ),
            MakePool(
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>(),
                AncientOption<MonsoonCharm>()
            ));

    public override IEnumerable<EventOption> AllPossibleOptions => [];

    public override Color ButtonColor => new("16161D");

    public override Color DialogueColor => new("0D0D11");

    public override bool IsValidForAct(ActModel act)
    {
        return false;
    }
}