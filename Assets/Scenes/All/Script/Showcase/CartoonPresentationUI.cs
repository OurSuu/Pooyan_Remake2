using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

/// <summary>
/// ตัวช่วยสร้าง UI สไตล์การ์ตูน (Matcha Squishy SDF + DynamicOS Thai Fallback + Pastel Cards)
/// ใช้ร่วมกันสำหรับ Scene นำเสนอแบบแยกช่อง (Multi-Booth)
/// </summary>
public static class CartoonPresentationUI
{
    public static readonly Color ColOutline = new Color(0.23f, 0.13f, 0.09f, 1f);
    public static readonly Color ColCreamCard = new Color(1.00f, 0.97f, 0.90f, 0.99f);
    public static readonly Color ColDarkCocoa = new Color(0.22f, 0.13f, 0.09f, 1f);
    public static readonly Color ColHeaderDark = new Color(0.18f, 0.14f, 0.24f, 0.96f);

    public static readonly Color ColProgPill = new Color(0.18f, 0.58f, 0.94f, 1f);
    public static readonly Color ColProgBox = new Color(0.89f, 0.95f, 1.00f, 1f);

    public static readonly Color ColSoundPill = new Color(0.16f, 0.70f, 0.44f, 1f);
    public static readonly Color ColSoundBox = new Color(0.89f, 0.98f, 0.92f, 1f);

    public static readonly Color ColVfxPill = new Color(0.95f, 0.47f, 0.22f, 1f);
    public static readonly Color ColVfxBox = new Color(1.00f, 0.93f, 0.86f, 1f);

    public static readonly Color ColDemoPill = new Color(0.90f, 0.60f, 0.10f, 1f);
    public static readonly Color ColDemoBox = new Color(1.00f, 0.95f, 0.78f, 1f);

    public static TMP_FontAsset ResolveCartoonFontWithThaiFallback(TMP_FontAsset preferred, out TMP_FontAsset runtimeThaiFallback)
    {
        runtimeThaiFallback = null;
        TMP_FontAsset font = preferred;

        if (font == null)
        {
            foreach (var f in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (f != null && f.name.IndexOf("Matcha", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    font = f;
                    break;
                }
            }
        }

        if (font == null)
            font = TMP_Settings.defaultFontAsset;

        EnsureThaiFallbackForFont(font, ref runtimeThaiFallback);
        return font;
    }

    private static void EnsureThaiFallbackForFont(TMP_FontAsset targetFont, ref TMP_FontAsset runtimeThaiFallback)
    {
        if (targetFont == null) return;
        if (targetFont.HasCharacter('\u0E01', searchFallbacks: true, tryAddCharacter: true)) return;

        foreach (var existing in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
        {
            if (existing != null && existing != targetFont && existing.HasCharacter('\u0E01', searchFallbacks: false, tryAddCharacter: true))
            {
                AddFallbackFont(targetFont, existing);
                return;
            }
        }

        (string family, string style)[] candidates =
        {
            ("Mali", "Bold"),
            ("Mali", "SemiBold"),
            ("Mali", "Regular"),
            ("Prompt", "Medium"),
            ("Prompt", "Regular"),
            ("Kanit", "Medium"),
            ("Kanit", "Regular"),
            ("Noto Sans Thai", "SemiBold"),
            ("Noto Sans Thai", "Regular"),
            ("Leelawadee UI", "Bold"),
            ("Leelawadee UI", "Regular"),
            ("Tahoma", "Bold"),
            ("Tahoma", "Regular")
        };

        foreach (var (family, style) in candidates)
        {
            TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(family, style, 64);
            if (TryAttachThaiFallback(targetFont, created, ref runtimeThaiFallback)) return;
        }

        string[] keywords = { "mali", "prompt", "kanit", "leelauib", "leelawui", "tahomabd", "tahoma", "sarabun", "thai" };
        string[] osPaths = Font.GetPathsToOSFonts();
        if (osPaths != null)
        {
            foreach (string kw in keywords)
            {
                foreach (string p in osPaths)
                {
                    if (string.IsNullOrEmpty(p)) continue;
                    if (p.IndexOf(kw, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (!p.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) && !p.EndsWith(".otf", StringComparison.OrdinalIgnoreCase)) continue;

                    TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(p, 0, 64, 9, GlyphRenderMode.SDFAA, 1024, 1024);
                    if (TryAttachThaiFallback(targetFont, created, ref runtimeThaiFallback)) return;
                }
            }
        }
    }

    private static bool TryAttachThaiFallback(TMP_FontAsset targetFont, TMP_FontAsset candidate, ref TMP_FontAsset runtimeThaiFallback)
    {
        if (candidate == null) return false;
        if (candidate.HasCharacter('\u0E01', searchFallbacks: false, tryAddCharacter: true))
        {
            runtimeThaiFallback = candidate;
            AddFallbackFont(targetFont, candidate);
            return true;
        }
        UnityEngine.Object.Destroy(candidate);
        return false;
    }

    private static void AddFallbackFont(TMP_FontAsset targetFont, TMP_FontAsset fallback)
    {
        if (targetFont == null || fallback == null) return;
        if (targetFont.fallbackFontAssetTable == null)
            targetFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
        if (!targetFont.fallbackFontAssetTable.Contains(fallback))
            targetFont.fallbackFontAssetTable.Add(fallback);
    }

    public static GameObject EnsureEventSystem()
    {
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include) != null)
            return null;

        GameObject go = new GameObject("[WeekPresentationEventSystem]");
        go.AddComponent<EventSystem>();
        Type inputSysModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSysModuleType != null)
            go.AddComponent(inputSysModuleType);
        else
            go.AddComponent<StandaloneInputModule>();
        return go;
    }

    public static Sprite CreateRoundedSprite(out Texture2D tex)
    {
        const int size = 64;
        const float radius = 16f;
        tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        float half = size * 0.5f;
        float innerHalf = half - radius;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs((x + 0.5f) - half) - innerHalf);
                float dy = Mathf.Max(0f, Mathf.Abs((y + 0.5f) - half) - innerHalf);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(radius + 0.5f - dist);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();

        return Sprite.Create(
            tex,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(18f, 18f, 18f, 18f));
    }

    public static GameObject CreateRoundedPanel(Transform parent, Sprite roundedSprite, string name, Color color, Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        if (sizeDelta != Vector2.zero) rt.sizeDelta = sizeDelta;
        var img = go.GetComponent<Image>();
        img.sprite = roundedSprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        return go;
    }

    public static void BuildRoleBox(Transform parent, Sprite roundedSprite, TMP_FontAsset font, string badgeTitle, Color pillColor, Color boxBgColor, string bodyText, float bodyFontSize = 13.5f, bool compact = false)
    {
        GameObject box = CreateRoundedPanel(parent, roundedSprite, "Section_" + badgeTitle, boxBgColor, Vector2.zero);
        if (compact)
        {
            var hlg = box.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(6, 6, 3, 3);
            hlg.spacing = 6f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            GameObject compactPill = CreateRoundedPanel(box.transform, roundedSprite, "Badge", pillColor, new Vector2(88f, 20f));
            var compactPillLe = compactPill.AddComponent<LayoutElement>();
            compactPillLe.preferredWidth = 88f;
            compactPillLe.minWidth = 88f;
            compactPillLe.preferredHeight = 20f;
            var compactPillTmp = CreateTmpText(compactPill.transform, font, badgeTitle, 10.5f, Color.white, FontStyles.Bold, TextAlignmentOptions.Center, addShadow: true);
            StretchFill(compactPillTmp.rectTransform, 2f);

            var txt = CreateTmpText(box.transform, font, bodyText, bodyFontSize, ColDarkCocoa, FontStyles.Normal, TextAlignmentOptions.MidlineLeft, addShadow: false);
            var txtLe = txt.gameObject.AddComponent<LayoutElement>();
            txtLe.flexibleWidth = 1f;
            return;
        }

        var vlg = box.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(10, 10, 6, 7);
        vlg.spacing = 4f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        GameObject badgeRow = new GameObject("BadgeRow", typeof(RectTransform));
        badgeRow.transform.SetParent(box.transform, false);
        var rowLayout = badgeRow.AddComponent<HorizontalLayoutGroup>();
        rowLayout.childControlWidth = false;
        rowLayout.childControlHeight = true;
        rowLayout.childForceExpandWidth = false;
        rowLayout.childForceExpandHeight = false;

        GameObject pill = CreateRoundedPanel(badgeRow.transform, roundedSprite, "Badge", pillColor, new Vector2(150f, 22f));
        var pillLe = pill.AddComponent<LayoutElement>();
        pillLe.preferredWidth = 150f;
        pillLe.preferredHeight = 22f;
        var pillTmp = CreateTmpText(pill.transform, font, badgeTitle, 11.5f, Color.white, FontStyles.Bold, TextAlignmentOptions.Center, addShadow: true);
        StretchFill(pillTmp.rectTransform, 4f);

        CreateTmpText(box.transform, font, bodyText, bodyFontSize, ColDarkCocoa, FontStyles.Normal, TextAlignmentOptions.TopLeft, addShadow: false);
    }

    public static GameObject CreateCartoonButton(
        Transform parent,
        Sprite roundedSprite,
        TMP_FontAsset font,
        string label,
        Color bgColor,
        float width,
        float height,
        float fontSize,
        Action onClick,
        out Image innerImage,
        out TextMeshProUGUI labelTmp)
    {
        GameObject btnOutline = CreateRoundedPanel(parent, roundedSprite, "Btn_" + label, ColOutline, new Vector2(width, height));
        var le = btnOutline.AddComponent<LayoutElement>();
        if (width > 0f)
        {
            le.preferredWidth = width;
            le.minWidth = width;
        }
        else
        {
            le.flexibleWidth = 1f;
        }
        le.preferredHeight = height;
        le.minHeight = height;

        GameObject inner = CreateRoundedPanel(btnOutline.transform, roundedSprite, "Inner", bgColor, Vector2.zero);
        StretchFill(inner.GetComponent<RectTransform>(), 3f);
        innerImage = inner.GetComponent<Image>();

        var shadow = btnOutline.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.28f);
        shadow.effectDistance = new Vector2(0f, -2f);

        var btn = btnOutline.AddComponent<Button>();
        btn.targetGraphic = innerImage;
        if (onClick != null) btn.onClick.AddListener(() => onClick());

        labelTmp = CreateTmpText(inner.transform, font, label, fontSize, Color.white, FontStyles.Bold, TextAlignmentOptions.Center, addShadow: true);
        StretchFill(labelTmp.rectTransform, 4f);
        return btnOutline;
    }

    public static TextMeshProUGUI CreateTmpText(Transform parent, TMP_FontAsset font, string text, float fontSize, Color color, FontStyles style, TextAlignmentOptions align, bool addShadow)
    {
        GameObject go = new GameObject("TMP_Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.fontStyle = style;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;

        if (addShadow)
        {
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0.18f, 0.08f, 0.05f, 0.80f);
            sh.effectDistance = new Vector2(1.3f, -1.5f);
        }
        return tmp;
    }

    public static void StretchFill(RectTransform rt, float inset)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }
}
