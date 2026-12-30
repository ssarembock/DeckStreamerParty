using DeckParty.Core;
using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// Deck Party > Testing > Random Mix Sales (2026-12-29): every new Random Mix game in this editor puts exactly 1, 2 or 3
    /// cards on sale, instead of the normal chances (half the games have none), so the sale can be tried at once. It applies
    /// when a game is made (a new run, not a saved one), on the host's editor online. It survives entering Play and stays on
    /// until Normal Chances is picked or the editor is closed.
    /// </summary>
    [InitializeOnLoad]
    internal static class ShopSalesTestMenu
    {
        const string Root = "Deck Party/Testing/Random Mix Sales/";
        const string Key = "DeckParty.ForceSaleCount";

        static ShopSalesTestMenu()
        {
            // Entering Play reloads the scripts, which clears the setting: bring it back from this editor session.
            ShopDiscounts.ForcedCount = SessionState.GetInt(Key, 0);
        }

        [MenuItem(Root + "Normal Chances", priority = 340)]
        static void Normal() => Set(0);

        [MenuItem(Root + "Always 1 Card on Sale", priority = 351)]
        static void One() => Set(1);

        [MenuItem(Root + "Always 2 Cards on Sale", priority = 352)]
        static void Two() => Set(2);

        [MenuItem(Root + "Always 3 Cards on Sale", priority = 353)]
        static void Three() => Set(3);

        [MenuItem(Root + "Normal Chances", true)]
        static bool NormalCheck() => Check(Root + "Normal Chances", 0);

        [MenuItem(Root + "Always 1 Card on Sale", true)]
        static bool OneCheck() => Check(Root + "Always 1 Card on Sale", 1);

        [MenuItem(Root + "Always 2 Cards on Sale", true)]
        static bool TwoCheck() => Check(Root + "Always 2 Cards on Sale", 2);

        [MenuItem(Root + "Always 3 Cards on Sale", true)]
        static bool ThreeCheck() => Check(Root + "Always 3 Cards on Sale", 3);

        static bool Check(string path, int count)
        {
            Menu.SetChecked(path, ShopDiscounts.ForcedCount == count);
            return true;
        }

        static void Set(int count)
        {
            ShopDiscounts.ForcedCount = count;
            if (count > 0) SessionState.SetInt(Key, count);
            else SessionState.EraseInt(Key);
            Debug.Log(count > 0
                ? $"[DeckParty] Every new Random Mix game puts {count} card{(count == 1 ? "" : "s")} on sale (start a new run; online, on this editor's host)."
                : "[DeckParty] Random Mix sales are back to the normal chances (50% none, 39% one card, 10% two, 1% three).");
        }
    }
}
