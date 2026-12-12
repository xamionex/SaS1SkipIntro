using HarmonyLib;
using ProjectTower.gamestate;
using ProjectTower.player;

namespace SaS1SkipIntro;

[HarmonyPatch(typeof(GameStateManager), "Update")]
public static class GameStateUpdatePatch
{
    private static int _lastGameState = -1;
    private static bool _logged;

    [HarmonyPostfix]
    public static void Postfix()
    {
        var currentState = GameStateManager.gameState;
        var previousState = _lastGameState;
        _lastGameState = currentState;

        // GameStateManager.Update only runs in-game. Its quit block moves the game to the
        // menu intro state, so a 1 -> 2 transition here is the return to the main menu.
        if (previousState != GameStateManager.GAME_STATE_PLAYING ||
            currentState != GameStateManager.GAME_STATE_MENU_INTRO ||
            !SaS1SkipIntro.SkipMainMenuIntro.Value)
            return;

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
            SaS1SkipIntro.Instance.Log.LogInfo("Skipped the main menu intro, showing the Press Start menu.");
        }
    }
}
