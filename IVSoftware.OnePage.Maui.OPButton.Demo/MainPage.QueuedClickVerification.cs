#if DEBUG
using System.Diagnostics;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;

namespace IVSoftware.OnePage.Maui.OPButton.Demo;

partial class MainPage
{
    // Opt-in Windows acceptance probe. Delay just the first accepted click.
    private void VerifyQueuedClick()
    {
        // MAUI can enter the pressed visual state before raising the raw event.
        var elapsed = Stopwatch.StartNew();
        var trace = new List<string>();
        CounterBtn.Pressed += Down;
        CounterBtn.Released += Up;
        CounterBtn.Clicked += FirstClick;
        ButtonSurface.PropertyChanged += SurfaceChanged;
        StatusLabel.PropertyChanged += StatusChanged;

        void Record(string text) => trace.Add($"{elapsed.Elapsed.TotalMilliseconds:F1} ms  {text}");

        void Down(object? sender, EventArgs args)
        {
            var e = (ClickableEventArgs)args;
            Record($"Pressed Locked={e.Locked} Reselected={e.Reselected}");
        }

        void Up(object? sender, EventArgs args) => Record("Released");

        void SurfaceChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(Grid.BackgroundColor))
                Record($"Surface {ButtonSurface.BackgroundColor?.ToArgbHex()} IsPressed={CounterBtn.IsPressed}");
        }

        void StatusChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(Label.Text)) Record($"Label {StatusLabel.Text}");
        }

        async void FirstClick(object? sender, EventArgs args)
        {
            CounterBtn.Clicked -= FirstClick;
            var e = (ClickableEventArgs)args;
            _ = e.RunAsync(async () =>
            {
                Record("Work started");
                await Task.Delay(1000);
                Record("Work finished");
            });
            await e;
            Record($"Completed {CounterBtn.Text}");
            CounterBtn.Pressed -= Down;
            CounterBtn.Released -= Up;
            ButtonSurface.PropertyChanged -= SurfaceChanged;
            StatusLabel.PropertyChanged -= StatusChanged;
            await File.WriteAllLinesAsync(Path.Combine(AppContext.BaseDirectory, "queued-click.txt"), trace);
        }
    }
}
#endif
