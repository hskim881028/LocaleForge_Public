#if UNITY_EDITOR
using UnityEditor;
#endif
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using Object = UnityEngine.Object;

[DisallowMultipleComponent]
[RequireComponent(typeof(CanvasRenderer))]
[RequireComponent(typeof(LocalizeStringEvent))]
public class CustomText : TextMeshProUGUI
{
    private LocalizeStringEvent _localizeStringEvent;
    private LocalizedString _localizedString;
    private bool _initialized;

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }

    private void Initialize()
    {
        if (_initialized)
            return;

        _localizeStringEvent = GetComponent<LocalizeStringEvent>();
        _localizedString = _localizeStringEvent.StringReference;
        _localizeStringEvent.OnUpdateString.RemoveListener(SetTextInternal);
        _localizeStringEvent.OnUpdateString.AddListener(SetTextInternal);
        _initialized = true;
    }

    public void Set(string key, int value)
    {
        var variable = GetOrAddVariable<IntVariable>(key);
        variable.Value = value;
        Refresh();
    }

    public void Set(string key, float value)
    {
        var variable = GetOrAddVariable<FloatVariable>(key);
        variable.Value = value;
        Refresh();
    }

    public void Set(string key, string value)
    {
        var variable = GetOrAddVariable<StringVariable>(key);
        variable.Value = value ?? string.Empty;
        Refresh();
    }

    public void Set(string key, bool value)
    {
        var variable = GetOrAddVariable<BoolVariable>(key);
        variable.Value = value;
        Refresh();
    }

    public void Set(string key, Object value)
    {
        var variable = GetOrAddVariable<ObjectVariable>(key);
        variable.Value = value;
        Refresh();
    }

    private T GetOrAddVariable<T>(string key)
        where T : class, IVariable, new()
    {
        Initialize();

        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException("Localized variable key is null or empty.");
        }

        if (!_localizedString.TryGetValue(key, out var value))
        {
            var variable = new T();
            _localizedString.Add(key, variable);
            return variable;
        }

        if (value is T typedValue)
        {
            return typedValue;
        }

        throw new InvalidOperationException($"Localized variable '{key}' already exists but type is different. Expected: {typeof(T).Name}");
    }

    private void Refresh()
    {
        _localizeStringEvent.RefreshString();
    }

    private void SetTextInternal(string value)
    {
        text = value;
    }

#if UNITY_EDITOR
    protected override void Reset()
    {
        base.Reset();
        isTextObjectScaleStatic = true;
        raycastTarget = false;
        extraPadding = false;
        maskable = false;
        styleSheet = TMP_Settings.GetStyleSheet();
        EditorUtility.SetDirty(this);
    }
#endif
}
