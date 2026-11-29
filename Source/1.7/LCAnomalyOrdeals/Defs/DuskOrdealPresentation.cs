using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace LCAnomalyOrdeals.Defs
{
    public sealed class DuskOrdealPresentation
    {
        public string variant;
        public ColorInt color = new ColorInt(255, 255, 255);
        public string startKickerKey = "LCOrdeal_PresentationDusk";
        public string startTitleKey;
        public string startTextKey;
        public string successKickerKey = "LCOrdeal_PresentationSuppressed";
        public string successTitleKey;
        public string successTextKey;
        public string failureKickerKey = "LCOrdeal_PresentationFailed";
        public string failureTitleKey;
        public string failureTextKey;
        public SoundDef startSound;
        public SoundDef successSound;
        public SoundDef failureSound;

        public IEnumerable<string> ConfigErrors()
        {
            if (variant.NullOrEmpty()) yield return "variant is required";
            if (startTitleKey.NullOrEmpty() || startTextKey.NullOrEmpty()) yield return variant + " start title/text keys are required";
            if (successTitleKey.NullOrEmpty() || successTextKey.NullOrEmpty()) yield return variant + " success title/text keys are required";
            if (failureTitleKey.NullOrEmpty() || failureTextKey.NullOrEmpty()) yield return variant + " failure title/text keys are required";
        }
    }
}
