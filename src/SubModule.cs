using TaleWorlds.MountAndBlade;
using TaleWorlds.Library;

namespace NavalDLCFix
{
    public class SubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            Debug.Print("[NavalDLCFix] SubModule Loading...");
            NavalDLCPatcher.ApplyPatches();
        }

        public override void OnGameInitializationFinished(Game game)
        {
            base.OnGameInitializationFinished(game);
            Debug.Print("[NavalDLCFix] Game initialized - Patch active");
        }
    }
}