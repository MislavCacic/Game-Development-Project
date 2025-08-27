using System.Collections.Generic;
using UnityEngine;

public static class Leaderboard
{
    const int MaxKeep = 20;

    struct Entry { public int moves; public int time; public string mode; }

    public static void AddResult (int moves, int timeSeconds)
    {
        var list = Load();
        string modeName = GameModeConfig.Selected.ToString();

        list.Add(new Entry { moves = moves, time = timeSeconds, mode = modeName });
        list.Sort((a, b) => a.moves != b.moves ? a.moves.CompareTo(b.moves)
                                               : a.time.CompareTo(b.time));

        if (list.Count > MaxKeep)
            list.RemoveRange(MaxKeep, list.Count - MaxKeep);

        Save(list);
    }

    public static List<(int moves, int time, string mode)> GetTop(int n)
    {
        var list = Load();
        var res = new List<(int, int, string)>(Mathf.Min(n, list.Count));

        for (int i = 0; i < list.Count && i < n; i++)
            res.Add((list[i].moves, list[i].time, list[i].mode));

        return res;
    }

    static List<Entry> Load()
    {
        int count = PlayerPrefs.GetInt("lb_count", 0);
        var list = new List<Entry>(count);

        for (int i = 0; i < count; i++)
        {
            int m = PlayerPrefs.GetInt($"lb_m_{i}", 9999);
            int t = PlayerPrefs.GetInt($"lb_t_{i}", 9999);
            string mode = PlayerPrefs.GetString($"lb_mode_{i}", "Unknown");

            list.Add(new Entry { moves = m, time = t, mode = mode });
        }

        return list;
    }

    static void Save (List<Entry> list)
    {
        PlayerPrefs.SetInt("lb_count", list.Count);

        for (int i = 0; i < list.Count; i++)
        {
            PlayerPrefs.SetInt($"lb_m_{i}", list[i].moves);
            PlayerPrefs.SetInt($"lb_t_{i}", list[i].time);
            PlayerPrefs.SetString($"lb_mode_{i}", list[i].mode);
        }

        PlayerPrefs.Save();
    }
}