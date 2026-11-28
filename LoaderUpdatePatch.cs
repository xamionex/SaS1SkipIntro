using HarmonyLib;
using ProjectTower.gamestate;
using ProjectTower.player;

namespace SaS1SkipIntro;

[HarmonyPatch(typeof(Loader), "Update")]
public static class LoaderUpdatePatch
{
    private static bool _logged;

    [HarmonyPrefix]
    public static bool Prefix()
    {
        if (!SaS1SkipIntro.Enabled.Value || !Loader.loaded)
            return true;

        // The loader owns the three startup screens. Switching to the menu intro state here
        // drops them all and leaves the menu at its PressStart level.
        GameStateManager.gameState = GameStateManager.GAME_STATE_MENU_INTRO;

        // Start with the title logo fully assembled so the menu is not gated on its animation.
        LogoRender.drawFrame = 5f;
        LogoRender.drawAlpha = 5f;
        LogoRender.logoAlpha = 1f;

        var mainPlayerIdx = GameStateManager.mainPlayerIdx;
        if (mainPlayerIdx >= 0 && mainPlayerIdx < PlayerMgr.player.Length && PlayerMgr.player[mainPlayerIdx] != null)
        {
            var menuMgr = PlayerMgr.player[mainPlayerIdx].menuMgr;
            menuMgr.transMode = 0;
            menuMgr.transFrame = 0f;
        }

        if (!_logged)
        {
            _logged = true;
            SaS1SkipIntro.Instance.Log.LogInfo("Skipped the intro, showing the Press Start menu.");
        }

        return false;
    }
}
