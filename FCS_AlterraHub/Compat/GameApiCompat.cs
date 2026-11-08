// Adapters for game APIs that changed in Subnautica 2.0 ("Living Large", Dec 2022) and later.
// They keep the old call shapes used throughout the FCS mods and forward to the current API,
// so the many call sites stay unchanged. Declared in the global namespace on purpose:
// every FCS mod sees them without an extra using directive.
using System.Collections;
using System.Collections.Generic;
using FMOD;
using Nautilus.Utility;
using UnityEngine;

/// <summary>Old (pre-2.0) HandReticle text API, mapped onto HandReticle.SetText/SetTextRaw.</summary>
public static class FcsHandReticleCompat
{
    public static void SetInteractText(this HandReticle reticle, string text)
        => reticle.SetInteractText(text, string.Empty, true, false, true);

    public static void SetInteractText(this HandReticle reticle, string text1, string text2)
        => reticle.SetInteractText(text1, text2, true, true, true);

    public static void SetInteractText(this HandReticle reticle, string text1, string text2, bool translate1, bool translate2, bool addInstructions)
    {
        reticle.SetText(HandReticle.TextType.Hand, text1 ?? string.Empty, translate1,
            addInstructions ? GameInput.Button.LeftHand : GameInput.Button.None);
        reticle.SetText(HandReticle.TextType.HandSubscript, text2 ?? string.Empty, translate2);
    }

    public static void SetInteractTextRaw(this HandReticle reticle, string text1, string text2)
    {
        reticle.SetTextRaw(HandReticle.TextType.Hand, text1 ?? string.Empty);
        reticle.SetTextRaw(HandReticle.TextType.HandSubscript, text2 ?? string.Empty);
    }

    public static void SetUseTextRaw(this HandReticle reticle, string text1, string text2)
    {
        reticle.SetTextRaw(HandReticle.TextType.Use, text1 ?? string.Empty);
        reticle.SetTextRaw(HandReticle.TextType.UseSubscript, text2 ?? string.Empty);
    }
}

/// <summary>
/// The pre-2.0 experimental branch briefly had async inventory pickups; the current game is
/// synchronous again. These keep the experimental-branch call sites compiling.
/// </summary>
public static class FcsInventoryCompat
{
    public static IEnumerator PickupAsync(this Inventory inventory, Pickupable pickupable, IOut<bool> result, bool noMessage = false)
    {
        var ok = inventory.Pickup(pickupable, noMessage);
        result?.Set(ok);
        yield break;
    }

    public static IEnumerator ForcePickupAsync(this Inventory inventory, Pickupable pickupable)
    {
        inventory.ForcePickup(pickupable);
        yield break;
    }
}

/// <summary>Replacements for game data tables that were removed or moved.</summary>
public static class FcsGameData
{
    private static Dictionary<TechType, TechType> _cookedCreatureList;

    /// <summary>
    /// Raw -> cooked food map. Was CraftData.cookedCreatureList before 2.0; now each entry's
    /// "processed" property in TechData.
    /// </summary>
    public static Dictionary<TechType, TechType> CookedCreatureList
    {
        get
        {
            if (_cookedCreatureList != null && _cookedCreatureList.Count > 0) return _cookedCreatureList;

            var map = new Dictionary<TechType, TechType>();
            foreach (var techType in TechData.entries.Keys)
            {
                var processed = TechData.GetProcessed(techType);
                if (processed != TechType.None) map[techType] = processed;
            }

            _cookedCreatureList = map;
            return map;
        }
    }
}

/// <summary>SMLHelper's SoundChannel, used by its AudioUtils.PlaySound overload.</summary>
public enum SoundChannel
{
    Master,
    Music,
    Voice,
    Ambient
}

/// <summary>SMLHelper's AudioUtils.PlaySound, rebuilt on Nautilus' AudioUtils.TryPlaySound.</summary>
public static class FcsAudio
{
    public static Channel PlaySound(Sound sound, SoundChannel soundChannel)
    {
        var bus = soundChannel switch
        {
            SoundChannel.Music => AudioUtils.BusPaths.Music,
            SoundChannel.Voice => AudioUtils.BusPaths.VoiceOvers,
            SoundChannel.Ambient => AudioUtils.BusPaths.UnderwaterAmbient,
            _ => AudioUtils.BusPaths.SFX
        };

        AudioUtils.TryPlaySound(sound, bus, out var channel);
        return channel;
    }
}

/// <summary>
/// The 2.0 UI moved to TextMeshPro. FCS asset bundles use legacy UnityEngine.UI.Text, so where a game
/// component now requires a TextMeshProUGUI we swap the component in place, keeping its look.
/// </summary>
public static class FcsUiCompat
{
    public static TMPro.TextMeshProUGUI ReplaceWithTmp(this UnityEngine.UI.Text text)
    {
        if (text == null) return null;

        var go = text.gameObject;
        var existing = go.GetComponent<TMPro.TextMeshProUGUI>();
        if (existing != null) return existing;

        var value = text.text;
        var fontSize = text.fontSize;
        var color = text.color;
        var alignment = text.alignment;
        var raycast = text.raycastTarget;
        var rich = text.supportRichText;
        var wrap = text.horizontalOverflow == HorizontalWrapMode.Wrap;
        var bestFit = text.resizeTextForBestFit;
        var minSize = text.resizeTextMinSize;
        var maxSize = text.resizeTextMaxSize;
        var bold = text.fontStyle == FontStyle.Bold || text.fontStyle == FontStyle.BoldAndItalic;

        // A GameObject can only have one Graphic, so the legacy Text must go first.
        Object.DestroyImmediate(text, true);

        var tmp = go.AddComponent<TMPro.TextMeshProUGUI>();
        tmp.font = bold && Nautilus.Utility.FontUtils.Aller_W_Bd != null
            ? Nautilus.Utility.FontUtils.Aller_W_Bd
            : Nautilus.Utility.FontUtils.Aller_Rg;
        tmp.text = value;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.raycastTarget = raycast;
        tmp.richText = rich;
        tmp.enableWordWrapping = wrap;
        tmp.enableAutoSizing = bestFit;
        tmp.fontSizeMin = minSize;
        tmp.fontSizeMax = maxSize;
        tmp.alignment = alignment switch
        {
            TextAnchor.UpperLeft => TMPro.TextAlignmentOptions.TopLeft,
            TextAnchor.UpperCenter => TMPro.TextAlignmentOptions.Top,
            TextAnchor.UpperRight => TMPro.TextAlignmentOptions.TopRight,
            TextAnchor.MiddleLeft => TMPro.TextAlignmentOptions.Left,
            TextAnchor.MiddleCenter => TMPro.TextAlignmentOptions.Center,
            TextAnchor.MiddleRight => TMPro.TextAlignmentOptions.Right,
            TextAnchor.LowerLeft => TMPro.TextAlignmentOptions.BottomLeft,
            TextAnchor.LowerCenter => TMPro.TextAlignmentOptions.Bottom,
            TextAnchor.LowerRight => TMPro.TextAlignmentOptions.BottomRight,
            _ => TMPro.TextAlignmentOptions.Left
        };
        return tmp;
    }
}

/// <summary>GameInput.GetBindingName was removed in 2.0; this returns the display text of the bound key.</summary>
public static class FcsInput
{
    public static string GetBindingName(GameInput.Button button, GameInput.BindingSet bindingSet)
        => GameInput.GetDisplayText(GameInput.GetBinding(GameInput.PrimaryDevice, button, bindingSet));
}

/// <summary>Collection helpers the old game assembly provided as extension methods.</summary>
public static class FcsCollectionCompat
{
    public static bool AddIfNotPresent<T>(this HashSet<T> set, T item) => set.Add(item);
}
