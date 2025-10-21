using System.Collections.Generic;
using System;
using UnityEngine;
using FourtySevenSunshine.MaskProtoType.UISYSTEM;

[CreateAssetMenu(fileName = "UIData", menuName = "UISYSTEM/UI Data", order = 0)]
public class UIData : ScriptableObject
{
    [Serializable]
    public class UIPairExtend
    {
        public UIBase prefab;
    }

    [SerializeField] private List<UIPairExtend> uiList = new();

    private Dictionary<Type, UIPairExtend> dict;

    private void BuildDict()
    {
        if (dict != null) return;
        dict = new Dictionary<Type, UIPairExtend>();

        foreach (var pair in uiList)
        {
            if (pair.prefab == null) continue;
            var type = pair.prefab.GetType();

            if (!dict.ContainsKey(type))
                dict[type] = pair;
            else
                Debug.LogWarning($"[UIData] Duplicate UI type {type.Name} in config, ignored.");
        }
    }

    public UIPairExtend Get<T>() where T : UIBase
    {
        BuildDict();
        dict.TryGetValue(typeof(T), out var pair);
        return pair;
    }

    public IEnumerable<UIPairExtend> GetAll()
    {
        BuildDict();
        return dict.Values;
    }
}
