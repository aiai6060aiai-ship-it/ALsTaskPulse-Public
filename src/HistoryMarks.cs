// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

// Desktop shortcuts are independent of Codex receipts, tracking and settings drafts.
internal sealed class HistoryMarks
{
    private const string FileName="history-marks.json";
    private Store? store;
    public HashSet<string> Favorites {get;set;}=new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> PinnedProjects {get;set;}=new(StringComparer.OrdinalIgnoreCase);

    public static HistoryMarks Load(Store store)
    {
        var marks=store.Load<HistoryMarks>(FileName);
        marks.store=store;
        // JSON arrays don't preserve the comparer. Windows path keys ignore case.
        marks.Favorites=new(marks.Favorites??[],StringComparer.OrdinalIgnoreCase);
        marks.PinnedProjects=new(marks.PinnedProjects??[],StringComparer.OrdinalIgnoreCase);
        return marks;
    }

    public void ToggleFavorite(HistoryChat chat)=>Toggle(Favorites,chat.Id);
    public void TogglePin(HistoryProject project)=>Toggle(PinnedProjects,project.Key);
    private void Toggle(HashSet<string> keys,string key)
    {
        if(string.IsNullOrWhiteSpace(key))return;
        if(!keys.Add(key))keys.Remove(key);
        store?.Save(FileName,this);
    }
}
