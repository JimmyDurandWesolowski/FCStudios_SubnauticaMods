namespace FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Mono
{
    internal class FCSDeepDrillerSolarController : HandTarget, IHandTarget
    {
        private FCSDeepDrillerController _mono;

        public void OnHandHover(GUIHand hand)
        {
            HandReticle main = HandReticle.main;
            main.SetIcon(HandReticle.IconType.Default);
#if SUBNAUTICA_LEGACY // pre-2.0 API; 2.0+ shares the Below Zero API below
            main.SetInteractText(_mono.DeepDrillerPowerManager.GetSolarPowerData(), false, HandReticle.Hand.None);
#else
            main.SetText(HandReticle.TextType.Hand, _mono.DeepDrillerPowerManager.GetSolarPowerData(), false);
#endif
        }

        public void OnHandClick(GUIHand hand)
        {
            //Not needed for the solar panel
        }

        public void Setup(FCSDeepDrillerController mono)
        {
            _mono = mono;
        }
    }
}
