// SPDX-License-Identifier: MPL-2.0
using Microsoft.Data.Sqlite;
using System.Text.Json.Serialization;

namespace ALsTaskPulse;

internal sealed record HistoryProject(string Key,string Name,string Folder);

// Built once per history refresh. Directory names alone are not unique, and
// on older desktop installs project assignments may predate threads.project_id.
internal sealed class HistoryProjects
{
    private static readonly HistoryProject Unassigned=new("","未关联项目","");
    private readonly Dictionary<string,HistoryProject> projects=new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string,HistoryProject> folders=new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string,HistoryProject> assignments=new(StringComparer.OrdinalIgnoreCase);
    public bool HasProjectId {get;}

    public HistoryProjects(SqliteConnection db,string home)
    {
        using var query=db.CreateCommand();
        query.CommandText="SELECT 1 FROM pragma_table_info('threads') WHERE name='project_id'";
        HasProjectId=query.ExecuteScalar()!=null;
        query.CommandText="""
            SELECT (SELECT count(*) FROM pragma_table_info('projects') WHERE name IN ('id','name'))+
                   (SELECT count(*) FROM pragma_table_info('project_roots') WHERE name IN ('project_id','path'))
            """;
        if((long)query.ExecuteScalar()! == 4)
        {
            query.CommandText="""
                SELECT p.id,coalesce(p.name,''),coalesce(r.path,'')
                FROM projects p LEFT JOIN project_roots r ON r.project_id=p.id WHERE p.id IS NOT NULL
                """;
            using var rows=query.ExecuteReader();
            while(rows.Read())
            {
                string id=rows.GetString(0),name=rows.GetString(1).Trim(),path=Normalize(rows.GetString(2));
                if(!projects.TryGetValue(id,out var project))
                    projects[id]=project=new("id:"+id,name.Length>0?name:Label(path),path);
                if(path.Length>0)folders.TryAdd(path,project);
            }
        }
        ReadAssignments(home);
    }

    private sealed record LocalProject(string? Name,string[]? RootPaths);
    private sealed record Assignment(string? ProjectKind,string? ProjectId);
    private sealed class Membership
    {
        [JsonPropertyName("local-projects")] public Dictionary<string,LocalProject?>? Local {get;init;}
        [JsonPropertyName("thread-project-assignments")] public Dictionary<string,Assignment?>? Assigned {get;init;}
        [JsonPropertyName("projectless-thread-ids")] public string[]? Unassigned {get;init;}
    }
    private void ReadAssignments(string home)
    {
        try
        {
            using var file=new FileStream(Path.Combine(home,".codex-global-state.json"),FileMode.Open,
                FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
            var state=JsonSerializer.Deserialize<Membership>(file,JsonSerializerOptions.Web);
            if(state?.Assigned!=null&&state.Local!=null)
            {
                foreach(var (thread,assignment) in state.Assigned)
                {
                    if(assignment is not {ProjectKind:"local",ProjectId:{} id}||
                        !state.Local.TryGetValue(id,out var local)||local?.RootPaths?.FirstOrDefault() is not {} root)continue;
                    string folder=Normalize(root);
                    if(folder.Length==0)continue;
                    if(!folders.TryGetValue(folder,out var project))
                        folders[folder]=project=new("local:"+id,string.IsNullOrWhiteSpace(local.Name)?Label(folder):local.Name,folder);
                    assignments[thread]=project;
                }
            }
            foreach(var thread in state?.Unassigned??[])
                if(!string.IsNullOrEmpty(thread))assignments[thread]=Unassigned;
        }
        // The optional desktop file may be absent or in the middle of a save.
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException){}
    }
    private static string Normalize(string path)
    {
        path=path.Replace('/','\\').TrimEnd('\\');
        if(path.StartsWith(@"\\?\UNC\",StringComparison.OrdinalIgnoreCase))return @"\\"+path[8..];
        return path.StartsWith(@"\\?\",StringComparison.Ordinal)?path[4..]:path;
    }
    private static string Label(string folder)=>Path.GetFileName(folder) is {Length:>0} name?name:
        folder.Length>0?folder:"未命名项目";

    public HistoryProject Resolve(string thread,string cwd,string? id)
    {
        var folder=Normalize(cwd);
        if(!string.IsNullOrWhiteSpace(id))
        {
            if(!projects.TryGetValue(id,out var project))
                projects[id]=project=new("id:"+id,Label(folder),folder);
            return project;
        }
        if(assignments.TryGetValue(thread,out var assigned))return assigned;
        if(folder.Length==0)return Unassigned;
        if(!folders.TryGetValue(folder,out var match))
            folders[folder]=match=new("path:"+folder,Label(folder),folder);
        return match;
    }
}
