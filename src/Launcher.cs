using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

internal static class Launcher
{
    private static void Extract(string resourceName, string destination)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        using (Stream source = assembly.GetManifestResourceStream(resourceName))
        using (FileStream target = File.Create(destination))
        {
            if (source == null)
            {
                throw new InvalidOperationException("Missing resource: " + resourceName);
            }

            source.CopyTo(target);
        }
    }

    [STAThread]
    private static void Main()
    {
        string folder = Path.Combine(
            Path.GetTempPath(),
            "LIGHT-Launcher-Sakura-" + Process.GetCurrentProcess().Id);

        Directory.CreateDirectory(folder);
        Directory.CreateDirectory(Path.Combine(folder, "assets"));

        Extract("index.html", Path.Combine(folder, "index.html"));
        Extract(
            "assets/sakura-anime-background.png",
            Path.Combine(folder, "assets", "sakura-anime-background.png"));

        Process.Start(new ProcessStartInfo
        {
            FileName = Path.Combine(folder, "index.html"),
            UseShellExecute = true
        });
    }
}
