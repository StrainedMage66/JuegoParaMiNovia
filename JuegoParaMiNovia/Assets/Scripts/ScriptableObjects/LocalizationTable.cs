using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LocalizationTable", menuName = "PicnicGame/Localization Table")]
public class LocalizationTable : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public string key;
        [TextArea(1, 3)] public string spanish;
        [TextArea(1, 3)] public string english;
    }

    public List<Entry> entries = new List<Entry>();

    private Dictionary<string, Entry> _lookup;

    public string GetText(string key, bool isEnglish)
    {
        if (_lookup == null)
        {
            _lookup = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.key) && !_lookup.ContainsKey(entry.key))
                    _lookup.Add(entry.key, entry);
            }
        }

        if (_lookup.TryGetValue(key, out Entry found))
            return isEnglish ? found.english : found.spanish;

        return $"[{key}]";
    }
}