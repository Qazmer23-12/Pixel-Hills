using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class UIStyleApplier
{
    private const string SpriteFolder = "Assets/_UI/UI_Sprites_v2/";
    private const string MaterialFolder = "Assets/_UI/";
    private const string FontName = "LiberationSans Extended SDF";
    private const string FontAssetPath = "Assets/_UI/LiberationSans Extended SDF.asset";

    private static readonly string[] RedWords = { "quit", "exit", "delete", "overwrite" };

    private static readonly Color DarkText = new Color(0.227f, 0.133f, 0.078f);   
    private static readonly Color TitleText = new Color(0.941f, 0.549f, 0.157f);  

    [MenuItem("Tools/UI Style/Apply To Selection")]
    public static void ApplyToSelection()
    {
        GameObject[] roots = Selection.gameObjects;
        if (roots.Length == 0)
        {
            Debug.LogWarning("UI Style: select a Canvas or a panel in the Hierarchy first.");
            return;
        }

        int buttons = 0, sliders = 0, toggles = 0, titles = 0;

        foreach (GameObject root in roots)
        {
            foreach (Button b in root.GetComponentsInChildren<Button>(true)) { StyleButton(b); buttons++; }
            foreach (Slider s in root.GetComponentsInChildren<Slider>(true)) { StyleSlider(s); sliders++; }
            foreach (Toggle t in root.GetComponentsInChildren<Toggle>(true)) { StyleToggle(t); toggles++; }

            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.GetComponentInParent<Button>() != null) continue;      
                if (!text.name.ToLower().Contains("title")) continue;

                StyleTitle(text);
                titles++;
            }
        }

        Debug.Log($"UI Style applied: {buttons} buttons, {sliders} sliders, {toggles} toggles, {titles} titles.");
    }

    [MenuItem("Tools/UI Style/Make Cream Frame")]
    public static void MakeCreamFrame()
    {
        foreach (GameObject go in Selection.gameObjects)
            SetFrame(go, "UI_Frame_Cream");
    }

    [MenuItem("Tools/UI Style/Make Dark Frame")]
    public static void MakeDarkFrame()
    {
        foreach (GameObject go in Selection.gameObjects)
            SetFrame(go, "UI_Frame_Dark");
    }

    private static void SetFrame(GameObject go, string spriteName)
    {
        Image img = go.GetComponent<Image>();
        if (img == null)
        {
            Debug.LogWarning($"UI Style: '{go.name}' has no Image component.");
            return;
        }

        Undo.RecordObject(img, "UI Style");
        img.sprite = LoadSprite(spriteName);
        img.type = Image.Type.Sliced;
        img.fillCenter = true;
        img.color = Color.white;
        EditorUtility.SetDirty(img);
    }

    private static void StyleButton(Button button)
    {
        Image img = button.GetComponent<Image>();
        if (img == null) return;

        string lower = button.name.ToLower();
        string color = RedWords.Any(w => lower.Contains(w)) ? "Red" : "Yellow";

        Undo.RecordObject(img, "UI Style");
        img.sprite = LoadSprite($"UI_Btn_{color}_Normal");
        img.type = Image.Type.Sliced;
        img.color = Color.white;
        EditorUtility.SetDirty(img);

        Undo.RecordObject(button, "UI Style");
        button.targetGraphic = img;
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState
        {
            highlightedSprite = LoadSprite($"UI_Btn_{color}_Hover"),
            selectedSprite = LoadSprite($"UI_Btn_{color}_Hover"),
            pressedSprite = LoadSprite($"UI_Btn_{color}_Pressed"),
            disabledSprite = LoadSprite("UI_Btn_Disabled")
        };
        EditorUtility.SetDirty(button);

        Material noOutline = LoadMaterial("NoOutline");
        TMP_FontAsset fontAsset = LoadFontAsset();
        foreach (TMP_Text label in button.GetComponentsInChildren<TMP_Text>(true))
        {
            Undo.RecordObject(label, "UI Style");
            label.color = DarkText;
            if (fontAsset != null) label.font = fontAsset;
            if (noOutline != null) label.fontSharedMaterial = noOutline;
            EditorUtility.SetDirty(label);
        }
    }

    private static void StyleSlider(Slider slider)
    {
        Image background = slider.transform.Find("Background") != null
            ? slider.transform.Find("Background").GetComponent<Image>()
            : null;

        SetImage(background, "UI_Slider_Bg", Image.Type.Sliced);

        if (slider.fillRect != null)
            SetImage(slider.fillRect.GetComponent<Image>(), "UI_Slider_Fill", Image.Type.Sliced);

        if (slider.handleRect != null)
            SetImage(slider.handleRect.GetComponent<Image>(), "UI_Slider_Handle", Image.Type.Simple);
    }

    private static void StyleToggle(Toggle toggle)
    {
        SetImage(toggle.targetGraphic as Image, "UI_Toggle_Bg", Image.Type.Sliced);
        SetImage(toggle.graphic as Image, "UI_Toggle_Check", Image.Type.Simple);
    }

    private static void StyleTitle(TMP_Text text)
    {
        Undo.RecordObject(text, "UI Style");
        text.color = TitleText;

        TMP_FontAsset fontAsset = LoadFontAsset();
        if (fontAsset != null) text.font = fontAsset;
        Material titleMaterial = LoadMaterial("Title");
        if (titleMaterial != null) text.fontSharedMaterial = titleMaterial;

        EditorUtility.SetDirty(text);
    }

    private static void SetImage(Image img, string spriteName, Image.Type type)
    {
        if (img == null) return;

        Undo.RecordObject(img, "UI Style");
        img.sprite = LoadSprite(spriteName);
        img.type = type;
        img.color = Color.white;
        EditorUtility.SetDirty(img);
    }

    private static TMP_FontAsset LoadFontAsset()
    {
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
    }

    private static Sprite LoadSprite(string name)
    {
        string path = SpriteFolder + name + ".png";
        Sprite sprite = AssetDatabase.LoadAllAssetRepresentationsAtPath(path).OfType<Sprite>().FirstOrDefault();

        if (sprite == null)
            sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);

        if (sprite == null)
            Debug.LogWarning($"UI Style: sprite not found: {path}");

        return sprite;
    }

    private static Material LoadMaterial(string suffix)
    {
        string path = $"{MaterialFolder}{FontName} - {suffix}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
            Debug.LogWarning($"UI Style: material not found: {path}");

        return material;
    }
}