using System.Text.Json;
using System.IO;
using System.Security.Cryptography;

namespace RecallBell;

public sealed class Memory
{
    public int Due { get; set; }
    public int Streak { get; set; }
    public int Mistakes { get; set; }
    public int Correct { get; set; }
    public bool Skipped { get; set; }
    public double Priority => Skipped ? 2 : Streak == 0 ? 3 + Mistakes / (1.0 + Correct + Mistakes) : 1.0 / Streak;
}

public sealed class Totals
{
    public int Shown { get; set; }
    public int Right { get; set; }
    public int Wrong { get; set; }
    public int Count => Right + Wrong;
}

public sealed class TopicHistory
{
    public string Name { get; set; } = "";
    public Dictionary<DateOnly,Totals> Days { get; set; } = [];
    public DateOnly HourDate { get; set; }
    public Dictionary<int,Totals> Hours { get; set; } = [];
    public Totals Sum(DateOnly end,int days)
    {
        var result=new Totals();
        foreach(var (date,entry) in Days)
            if(date<=end && date>end.AddDays(-days)){
                result.Shown+=entry.Shown;
                result.Right+=entry.Right;
                result.Wrong+=entry.Wrong;
            }
        return result;
    }
    public void Add(DateTime time,bool? right)
    {
        var day=DateOnly.FromDateTime(time);
        if(HourDate!=day){ HourDate=day; Hours.Clear(); }
        if(!Days.ContainsKey(day)) Days[day]=new();
        if(!Hours.ContainsKey(time.Hour)) Hours[time.Hour]=new();
        foreach(var bucket in new[]{Days[day],Hours[time.Hour]})
            if(right==null)bucket.Shown++;else if(right==true)bucket.Right++;else bucket.Wrong++;
    }
}

public sealed record Card(Topic Topic,Question Question,string Key);

public sealed class Practice
{
    public int Round { get; set; }
    public string? Last { get; set; }
    public Dictionary<string,Memory> Items { get; set; } = [];
    public Dictionary<Guid,TopicHistory> History { get; set; } = [];
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Question,string> Keys=new();

    // A shuffled list of distractors is still the same exercise. For chronology
    // exercises the options define the actual question, so keep them in the key.
    static string Key(Question q)=>Keys.GetValue(q,x=>{
        var bytes=JsonSerializer.SerializeToUtf8Bytes(new {
            x.Picture,x.FlagCode,Text=x.Picture==null?x.Text.Trim():"",
            Answer=x.Options[x.CorrectIndex].Trim(),
            Choices=x.Picture==null?x.Options.Select(a=>a.Trim()).Order(StringComparer.Ordinal).ToArray():null
        });
        return Convert.ToHexString(SHA256.HashData(bytes));
    });

    public Card? Next(IEnumerable<Topic> topics)
    {
        var all=topics.Where(t=>t.Enabled).SelectMany(t=>t.Questions.Select(q=>new Card(t,q,Key(q))))
            .DistinctBy(c=>c.Key).ToList();
        if(all.Count==0)return null;
        int Due(Card c)=>Items.TryGetValue(c.Key,out var m)?m.Due:0;
        var due=all.Where(c=>Due(c)<=Round).ToList();
        if(due.Count==0){
            Round=all.Min(Due);
            due=all.Where(c=>Due(c)<=Round).ToList();
        }
        // Avoid an immediate repeat across the round boundary.
        if(due.Count>1)due.RemoveAll(c=>c.Key==Last);
        else if(due[0].Key==Last && all.Count>1){
            var alternatives=all.Where(c=>c.Key!=Last).ToList();
            var soon=alternatives.Min(Due);
            due=alternatives.Where(c=>Due(c)==soon).ToList();
        }
        var card=due.MaxBy(c=>Items.TryGetValue(c.Key,out var state)
            ? state.Priority+Random.Shared.NextDouble()*.65 : 5+Random.Shared.NextDouble())!;
        if(!Items.TryGetValue(card.Key,out var memory)) Items[card.Key]=memory=new();
        Last=card.Key;
        memory.Skipped=true;
        memory.Due=Round+1;
        return card;
    }
    public void MarkShown(Card card,DateTime local)
    {
        if(!History.TryGetValue(card.Topic.Id,out var stats))History[card.Topic.Id]=stats=new();
        stats.Name=card.Topic.Name;
        stats.Add(local,null);
    }

    public void Answer(Card card,bool right,DateTime local)
    {
        var m=Items[card.Key];
        if(!m.Skipped)return;
        m.Skipped=false;
        if(right){m.Correct++;m.Streak++;}else{m.Mistakes++;m.Streak=0;}
        m.Due=Round+(m.Streak switch{>=4=>4,>=2=>2,_=>1});
        if(!History.TryGetValue(card.Topic.Id,out var stats))History[card.Topic.Id]=stats=new();
        stats.Name=card.Topic.Name;
        stats.Add(local,right);
    }

    private static string FileName=>Path.Combine(DataStore.Folder,"practice.json");
    public static Practice Load()=>File.Exists(FileName)
        ? JsonSerializer.Deserialize<Practice>(File.ReadAllBytes(FileName))??throw new InvalidDataException(FileName)
        :new();
    public void Save()
    {
        Directory.CreateDirectory(DataStore.Folder);
        File.WriteAllBytes(FileName+".tmp",JsonSerializer.SerializeToUtf8Bytes(this));
        File.Move(FileName+".tmp",FileName,true);
    }
}

