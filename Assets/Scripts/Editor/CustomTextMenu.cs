#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Editor
{
    public static class CustomTextMenu
    {
        [MenuItem("GameObject/Custom UI/Text", false, 2001)]
        private static void CreateCustomText(MenuCommand menuCommand)
        {
            var go = new GameObject("Text");
            GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);
            Undo.RegisterCreatedObjectUndo(go, "Create Custom Text");

            var rectTransform = go.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(200f, 50f);

            var text = go.AddComponent<CustomText>();
            text.text = "New Text";
            text.fontSize = 24f;
            text.alignment = TextAlignmentOptions.Center;
            text.styleSheet = TMP_Settings.GetStyleSheet();
            text.isTextObjectScaleStatic = true;
            text.raycastTarget = false;
            text.extraPadding = false;
            text.maskable = false;

            var localizeStringEvent = go.GetComponent<LocalizeStringEvent>();
            localizeStringEvent.OnUpdateString.RemoveAllListeners();
            localizeStringEvent.OnUpdateString.AddListener(value => text.text = value);
            Selection.activeGameObject = go;
            EditorApplication.delayCall += () =>
            {
                if (go == null)
                    return;

                Selection.activeGameObject = go;
                EditorApplication.ExecuteMenuItem("Edit/Rename");
            };
        }
    }
}
#endif