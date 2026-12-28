using System.IO;
using System.Media;

namespace RecallBell;

public static class AudioFx
{
    private static readonly Dictionary<string, (MemoryStream stream, SoundPlayer player)> Cache = [];

    public static void Play(string name)
    {
        try
        {
            if (!Cache.TryGetValue(name, out var item))
            {
                var uri = new Uri($"pack://application:,,,/Mivu;component/Assets/{name}.wav");
                using var resource = System.Windows.Application.GetResourceStream(uri)?.Stream;
                if (resource is null) return;
                var memory = new MemoryStream();
                resource.CopyTo(memory);
                memory.Position = 0;
                var player = new SoundPlayer(memory);
                player.Load();
                item = (memory, player);
                Cache[name] = item;
            }
            item.player.Play();
        }
        catch { /* Audio is optional; never interrupt a question. */ }
    }
}
