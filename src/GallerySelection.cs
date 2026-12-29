// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

// Ordinary edits belong to the draft. A confirmed permanent removal also
// updates the saved selection and any open parent before this copy changes.
internal abstract class GallerySelection<T> where T:struct,Enum
{
    public static readonly T[] All=Enum.GetValues<T>();
    public T Selected {get;private set;}
    public HashSet<T> Deleted {get;}
    // Only the skin library opts in. A purged built-in ID stays out of
    // both lists, even when the app ships that same ID in a later release.
    public HashSet<T>? PermanentlyDeleted {get;}
    public int Count=>All.Length-Deleted.Count-(PermanentlyDeleted?.Count??0);
    protected GallerySelection(T selected,IEnumerable<T>? removed,IEnumerable<T>? permanent=null)
    {
        Deleted=removed?.ToHashSet()??[];
        PermanentlyDeleted=permanent?.ToHashSet();
        Selected=Normalize(selected,Deleted,PermanentlyDeleted);
    }
    public static T Normalize(T selected,HashSet<T>? deleted,HashSet<T>? permanent=null)
    {
        if(!Enum.IsDefined(selected))selected=All[0];
        permanent?.RemoveWhere(id=>!Enum.IsDefined(id));
        if(permanent?.Count==All.Length)permanent.Remove(selected);
        deleted?.RemoveWhere(id=>!Enum.IsDefined(id)||permanent?.Contains(id)==true);
        bool Available(T id)=>deleted?.Contains(id)!=true&&permanent?.Contains(id)!=true;
        if(Available(selected))return selected;
        foreach(var id in All)if(Available(id))return id;
        // A damaged file may hide every entry. Recover a restorable ID first.
        if(permanent?.Contains(selected)==true)selected=All.First(id=>!permanent.Contains(id));
        deleted?.Remove(selected);
        return selected;
    }
    public bool IsAvailable(T id)=>Enum.IsDefined(id)&&!Deleted.Contains(id)&&PermanentlyDeleted?.Contains(id)!=true;
    public void Select(T id)
    {
        if(IsAvailable(id))Selected=id;
    }
    public void Delete(T id,T fallback)
    {
        if(Count<=1||!IsAvailable(id))return;
        Deleted.Add(id);
        if(id.Equals(Selected))Selected=Normalize(fallback,Deleted,PermanentlyDeleted);
    }
    public void Purge(T id)
    {
        if(PermanentlyDeleted==null||!Deleted.Remove(id))return;
        PermanentlyDeleted.Add(id);
    }
}
