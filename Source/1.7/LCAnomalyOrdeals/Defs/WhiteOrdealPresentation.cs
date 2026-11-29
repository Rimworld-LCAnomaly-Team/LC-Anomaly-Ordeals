using System.Collections.Generic;
using RimWorld;
using Verse;

namespace LCAnomalyOrdeals.Defs
{
    public sealed class WhiteOrdealPresentation
    {
        public string stage;
        public ColorInt color = new ColorInt(225, 225, 215);
        public string startTitleKey;
        public string startTextKey;
        public string successTitleKey;
        public string successTextKey;
        public string failureTitleKey;
        public string failureTextKey;
        public SoundDef startSound;
        public SoundDef successSound;
        public SoundDef failureSound;
    }
}
