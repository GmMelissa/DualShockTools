using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace DualShockTools.Core;

/// <summary>A single finetune history entry.</summary>
public sealed class FinetuneHistoryEntry
{
    public string Id { get; set; }
    public long Timestamp { get; set; }
    public int[] Data { get; set; }
}

/// <summary>Manages finetune parameter history per controller serial number (max 10 entries each).</summary>
public static class FinetuneHistory
{
    private const int MaxEntriesPerController = 10;
    private const string StorageKey = "finetuneHistory";

    public static string Save(int[] finetuneData, string controllerSerialNumber)
    {
        if (finetuneData == null || finetuneData.Length != 12)
            throw new ArgumentException("Finetune data must be an array of 12 values");
        if (string.IsNullOrEmpty(controllerSerialNumber))
            throw new ArgumentException("Controller serial number is required");

        var allHistory = GetAll();
        var controllerHistory = allHistory.TryGetValue(controllerSerialNumber, out var existing)
            ? existing
            : new List<FinetuneHistoryEntry>();

        if (controllerHistory.Count > 0 && DataEquals(controllerHistory[0].Data, finetuneData))
        {
            controllerHistory[0].Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            allHistory[controllerSerialNumber] = controllerHistory;
            SaveAll(allHistory);
            return controllerHistory[0].Id;
        }

        var entry = new FinetuneHistoryEntry
        {
            Id = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Guid.NewGuid():N}",
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Data = (int[])finetuneData.Clone(),
        };

        controllerHistory.Insert(0, entry);
        while (controllerHistory.Count > MaxEntriesPerController)
            controllerHistory.RemoveAt(controllerHistory.Count - 1);

        allHistory[controllerSerialNumber] = controllerHistory;
        SaveAll(allHistory);
        return entry.Id;
    }

    public static List<FinetuneHistoryEntry> GetAll(string controllerSerialNumber)
    {
        if (string.IsNullOrEmpty(controllerSerialNumber))
            return new List<FinetuneHistoryEntry>();
        var allHistory = GetAll();
        return allHistory.TryGetValue(controllerSerialNumber, out var list)
            ? list
            : new List<FinetuneHistoryEntry>();
    }

    public static FinetuneHistoryEntry GetById(string id, string controllerSerialNumber)
        => GetAll(controllerSerialNumber).FirstOrDefault(e => e.Id == id);

    public static bool Delete(string id, string controllerSerialNumber)
    {
        var allHistory = GetAll();
        if (!allHistory.TryGetValue(controllerSerialNumber, out var list)) return false;
        int index = list.FindIndex(e => e.Id == id);
        if (index < 0) return false;
        list.RemoveAt(index);
        allHistory[controllerSerialNumber] = list;
        SaveAll(allHistory);
        return true;
    }

    public static void ClearAll(string controllerSerialNumber)
    {
        var allHistory = GetAll();
        if (allHistory.Remove(controllerSerialNumber))
            SaveAll(allHistory);
    }

    public static int[] GetDataById(string id, string controllerSerialNumber)
        => GetById(id, controllerSerialNumber)?.Data;

    private static Dictionary<string, List<FinetuneHistoryEntry>> GetAll()
    {
        try
        {
            var result = Storage.GetObject<Dictionary<string, List<FinetuneHistoryEntry>>>(StorageKey);
            return result ?? new Dictionary<string, List<FinetuneHistoryEntry>>();
        }
        catch
        {
            return new Dictionary<string, List<FinetuneHistoryEntry>>();
        }
    }

    private static void SaveAll(Dictionary<string, List<FinetuneHistoryEntry>> history)
    {
        try
        {
            Storage.SetObject(StorageKey, history);
        }
        catch (JsonException)
        {
            // ignore serialization failures
        }
    }

    private static bool DataEquals(int[] a, int[] b)
    {
        if (a == null || b == null || a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (a[i] != b[i]) return false;
        return true;
    }
}
