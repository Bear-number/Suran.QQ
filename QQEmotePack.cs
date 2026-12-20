using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Alife.Foundation;
using Alife.Framework;

namespace Suran.QQ;

/// <summary>内置表情包：随插件分发，加载时释放到 Storage/Emotes，插件卸载（目录被删）时清掉释放出去的文件。</summary>
public static class QQEmotePack
{
    const string ManifestName = ".suran-qq-emotes.txt";

    static string EmoteFolder => Path.Combine(AlifePath.StorageFolderPath, "Emotes");

    [InitializeOnLoad]
    public static void Release(PluginSystem pluginSystem)
    {
        string pluginDirectory = pluginSystem.PluginContext.GetPluginDirectoryPath(typeof(QQModule).Assembly.GetName().Name!);
        string source = Path.Combine(pluginDirectory, "Resources", "Emotes");
        if (Directory.Exists(source) == false)
        {
            return;
        }
        string target = EmoteFolder;
        Directory.CreateDirectory(target);
        List<string> released = new();
        foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories).OrderBy(path => path, StringComparer.Ordinal))
        {
            string relative = Path.GetRelativePath(source, file);
            released.Add(relative.Replace('\\', '/'));
            string destination = Path.Combine(target, relative);
            if (File.Exists(destination))
            {
                continue;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
        File.WriteAllLines(Path.Combine(target, ManifestName), released);
    }

    [UninitializeOnUnload]
    public static void Cleanup(PluginSystem pluginSystem)
    {
        string pluginDirectory = pluginSystem.PluginContext.GetPluginDirectoryPath(typeof(QQModule).Assembly.GetName().Name!);
        if (Directory.Exists(pluginDirectory))
        {
            // 重载或宿主退出时插件目录还在，不算卸载
            return;
        }
        string target = EmoteFolder;
        string manifest = Path.Combine(target, ManifestName);
        if (File.Exists(manifest) == false)
        {
            return;
        }
        string root = Path.GetFullPath(target);
        foreach (string line in File.ReadAllLines(manifest))
        {
            string relative = line.Trim();
            if (relative.Length == 0)
            {
                continue;
            }
            string full = Path.GetFullPath(Path.Combine(target, relative));
            if (full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) == false)
            {
                continue;
            }
            if (File.Exists(full))
            {
                File.Delete(full);
            }
        }
        File.Delete(manifest);
        foreach (string folder in Directory.GetDirectories(target, "*", SearchOption.AllDirectories).OrderByDescending(path => path.Length))
        {
            if (Directory.GetFileSystemEntries(folder).Length == 0)
            {
                Directory.Delete(folder);
            }
        }
        if (Directory.GetFileSystemEntries(target).Length == 0)
        {
            Directory.Delete(target);
        }
    }
}
