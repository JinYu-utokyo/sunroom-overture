// Windows desktop entry for Sunroom Overture. All artwork is embedded at build time.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

internal static class Launcher
{
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y,
                                            int width, int height, uint flags);

    private static string Phase(int hour)
    {
        if (hour < 6 || hour >= 20) return "night";
        if (hour < 9) return "dawn";
        return hour < 17 ? "day" : "sunset";
    }

    // The optional local shortcut supplies the interpreter found by the installer.
    // Previews and self-tests never reach this entry point.
    private static void LaunchTheme(string interpreter)
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var folder = Path.Combine(local, "SunroomCandidate");
        var start = Path.Combine(folder, "start.py");
        if (!File.Exists(Path.Combine(folder, ".sunroom-install.json")) || !File.Exists(start))
            throw new FileNotFoundException("请先安装晴空之室主题。");
        if (!Path.IsPathRooted(interpreter) || !File.Exists(interpreter) ||
            !String.Equals(Path.GetFileName(interpreter), "pythonw.exe", StringComparison.OrdinalIgnoreCase))
            throw new FileNotFoundException("找不到 pythonw.exe，请重新运行安装脚本。");

        var info = new ProcessStartInfo(interpreter, "-I -B \"" + start + "\"")
        {
            UseShellExecute = false,
            WorkingDirectory = folder,
            CreateNoWindow = true
        };
        using (var child = Process.Start(info))
        {
            if (child == null) throw new InvalidOperationException("未能启动晴空之室。");
        }
    }

    private static void Play(string phase)
    {
        var screen = Forms.Screen.FromPoint(Forms.Cursor.Position).Bounds;
        var app = new Application();
        var scene = new Sky(phase);
        var window = new Window
        {
            Title = "晴空之室 · 序曲",
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Background = Brushes.Transparent,
            AllowsTransparency = true,
            Topmost = true,
            ShowInTaskbar = false,
            Content = scene,
            Width = 1280,
            Height = 720
        };
        window.SourceInitialized += delegate
        {
            var handle = new WindowInteropHelper(window).Handle;
            const uint noZOrderOrActivate = 0x14;
            if (!SetWindowPos(handle, IntPtr.Zero, screen.Left, screen.Top,
                              screen.Width, screen.Height, noZOrderOrActivate))
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        };

        var clock = new Stopwatch();
        var limit = new DispatcherTimer { Interval = TimeSpan.FromSeconds(6) };
        bool finished = false;
        Action finish = delegate
        {
            if (finished) return;
            finished = true;
            window.Close();
        };
        limit.Tick += delegate { finish(); };
        window.PreviewKeyDown += (sender, e) =>
        {
            if (e.Key == Key.Escape || e.Key == Key.Space)
            {
                e.Handled = true;
                finish();
            }
        };
        window.PreviewMouseDown += (sender, e) => { e.Handled = true; finish(); };
        window.TouchDown += (sender, e) => { e.Handled = true; finish(); };

        double last = -1;
        EventHandler tick = delegate
        {
            double time = clock.Elapsed.TotalSeconds;
            if (time >= Sky.Duration) { finish(); return; }
            if (time - last < .014) return;
            last = time;
            scene.Clock = time;
            double a = Math.Min(1, (Sky.Duration - time) / .62);
            window.Opacity = a * a * (3 - 2 * a);
            scene.InvalidateVisual();
        };
        window.ContentRendered += delegate
        {
            if (clock.IsRunning) return;
            clock.Start();
            CompositionTarget.Rendering += tick;
        };
        window.Closed += delegate
        {
            finished = true;
            CompositionTarget.Rendering -= tick;
            limit.Stop();
        };
        limit.Start();
        app.Run(window);
    }

    private static readonly string[] Phases = { "dawn", "day", "sunset", "night" };

    // Render both variants without showing a window or writing image files.
    private static void Check()
    {
        foreach (bool mini in new[] { false, true })
        {
            Sky.UseMini = mini;
            foreach (string phase in Phases)
            {
                var scene = new Sky(phase);
                var visual = new DrawingVisual();
                using (var context = visual.RenderOpen()) scene.Paint(context, 480, 270, 2.28);
                var bitmap = new RenderTargetBitmap(480, 270, 96, 96, PixelFormats.Pbgra32);
                bitmap.Render(visual);
                var pixels = new uint[480 * 270];
                bitmap.CopyPixels(pixels, 480 * 4, 0);
                if (Array.TrueForAll(pixels, p => p == pixels[0]))
                    throw new InvalidDataException("Empty frame in " + phase);
            }
        }
    }

    [STAThread]
    private static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        bool check = args.Length == 1 && args[0] == "--check";
        try
        {
            if (check) { Check(); return 0; }
            string phase = Phase(DateTime.Now.Hour);
            bool launch = args.Length == 2 && args[0] == "--launch";
            if (!launch && args.Length != 0)
            {
                if (args[0] != "--preview" || args.Length > 3) return 2;
                if (args.Length > 1 && args[1] != "auto")
                {
                    if (Array.IndexOf(Phases, args[1]) < 0) return 2;
                    phase = args[1];
                }
                if (args.Length == 3 && args[2] != "mini") return 2;
                Sky.UseMini = args.Length == 3;
            }

            bool first;
            using (var mutex = new Mutex(false, @"Local\SunroomOverture.Community", out first))
            {
                if (!first) return 0;
                if (launch)
                {
                    LaunchTheme(args[1]);
                    if (!SystemParameters.ClientAreaAnimation || SystemParameters.HighContrast) return 0;
                }
                Play(phase);
            }
            return 0;
        }
        catch (Exception error)
        {
            if (check) Console.Error.WriteLine(error.Message);
            else MessageBox.Show(error.Message, "晴空之室 · 序曲", MessageBoxButton.OK, MessageBoxImage.Error);
            return 1;
        }
    }
}
