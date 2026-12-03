using System;
using System.Windows.Input;
using BigTed;
using Foundation;
using UIKit;

namespace BTProgressHUDDemo2
{
    public class MainViewModel
    {
        float progress = -1;
        NSTimer timer;

        Color[] colors =
        [
            Color.FromRgb(255, 59, 48),
            Color.FromRgb(255, 149, 0),
            Color.FromRgb(255, 204, 0),
            Color.FromRgb(76, 217, 100),
            Color.FromRgb(90, 200, 250),
            Color.FromRgb(0, 122, 255),
            Color.FromRgb(88, 86, 214),
            Color.FromRgb(255, 45, 85)
        ];

        public MainViewModel()
        {
            Items =
            [
                Create("Dismiss", () =>
                {
                    BTProgressHUD.Dismiss();
                }, false),
                Create("Show", () => { ProgressHUDAppearance.ActivityIndicatorScale = ProgressHUDAppearance.DefaultActivityIndicatorScale; BTProgressHUD.Show(); }, true),
                Create("Show with scaled activity indicator", () => { ProgressHUDAppearance.ActivityIndicatorScale = 2f; BTProgressHUD.Show(); }, true),
                Create("Show with large activity indicator and text", () => { ProgressHUDAppearance.ActivityIndicatorScale = 4f; BTProgressHUD.Show("Loading..."); }, true),
                Create("Show progress with large ring", () =>
                {
                    ProgressHUDAppearance.RingRadius = 40f;
                    ProgressHUDAppearance.RingThickness = 4f;
                    BTProgressHUD.Show("Uploading", 0.6f);
                }, true),
                Create("Cancel problem 3", () => BTProgressHUD.Show("Cancel", () => KillAfter(), "Cancel and text"), false),
                Create("Cancel problem 2", () => BTProgressHUD.Show("Cancel", () => KillAfter()), false),
                Create("Cancel problem", () => BTProgressHUD.Show("Cancel", () => KillAfter(), "This is a multilinetext\nSome more text\n more text\n and again more text"), false),
                Create("Show Message", () =>
                    BTProgressHUD.Show("Processing your image", 10, MaskType.Black), true),
                Create("Show Success", () =>
                {
                    BTProgressHUD.ShowSuccessWithStatus("Great success!");
                }, false),

                Create("Show Fail", () =>
                {
                    BTProgressHUD.ShowErrorWithStatus("Oh, thats bad");
                }, false),

                Create("Show Info", () =>
                {
                    BTProgressHUD.ShowInfoWithStatus("Notice me!");
                }, false),

                Create("Show Success (Outlined)", () =>
                {
                    BTProgressHUD.ShowSuccessWithStatus("Great success!", default, 1000, ImageStyle.Outline);
                }, false),

                Create("Show Fail (Outlined)", () =>
                {
                    BTProgressHUD.ShowErrorWithStatus("Oh, thats bad", default, 1000, ImageStyle.Outline);
                }, false),

                Create("Show Info (Outlined)", () =>
                {
                    BTProgressHUD.ShowInfoWithStatus("Notice me!", default, 1000, ImageStyle.Outline);
                }, false),

                Create("Show Success (Full Outlined)", () =>
                {
                    BTProgressHUD.ShowSuccessWithStatus("Great success!", default, 1000, ImageStyle.OutlineFull);
                }, false),

                Create("Show Fail (Full Outlined)", () =>
                {
                    BTProgressHUD.ShowErrorWithStatus("Oh, thats bad", default, 1000, ImageStyle.OutlineFull);
                }, false),

                Create("Show Info (Full Outlined)", () =>
                {
                    BTProgressHUD.ShowInfoWithStatus("Notice me!", default, 1000, ImageStyle.OutlineFull);
                }, false),

                Create("Toast", () =>
                {
                    BTProgressHUD.ShowToast("Hello from the toast", false, 1000);
                }, false),
                Create("Progress", () =>
                {
                    progress = 0;
                    BTProgressHUD.Show("Hello!", progress);
                    if (timer != null)
                    {
                        timer.Invalidate();
                    }
                    timer = NSTimer.CreateRepeatingTimer(0.5f, delegate
                    {
                        progress += 0.1f;
                        if (progress > 1)
                        {
                            timer.Invalidate();
                            timer = null;
                            BTProgressHUD.Dismiss();
                        }
                        else
                        {
                            BTProgressHUD.Show("Hello!", progress);
                        }
                    });
                    NSRunLoop.Current.AddTimer(timer, NSRunLoopMode.Common);
                }, false),
                Create("Customize", () =>
                {
                    ProgressHUDAppearance.RingColor = UIColor.Green;
                    ProgressHUDAppearance.RingBackgroundColor = UIColor.Brown;

                    ProgressHUDAppearance.HudBackgroundColor = UIColor.Brown;
                    ProgressHUDAppearance.HudTextColor = UIColor.Purple;
                    ProgressHUDAppearance.HudButtonTextColor = UIColor.Orange;
                    ProgressHUDAppearance.HudCornerRadius = 16;
                    ProgressHUDAppearance.HudTextAlignment = UITextAlignment.Left;
                    ProgressHUDAppearance.HudTextColor = UIColor.Cyan;
                    ProgressHUDAppearance.HudToastBackgroundColor = UIColor.Blue;
                }, false),
                Create("Reset Customization", ProgressHUDAppearance.ResetToDefaults, false),
                Create("GH117 ObjectDisposeException", async () =>
                {
                    var appWindow = GetActiveWindow();

                    try 
                    {
                        // Test 1: Immediate disposal after show
                        Console.WriteLine("Test 1: Immediate disposal after show");
                        var window1 = CreateWindow();
                        window1.RootViewController = new UIViewController();
                        window1.MakeKeyAndVisible();
                        BTProgressHUD.Show(window1, "Test 1");
                        window1.Dispose();
                        appWindow.MakeKeyAndVisible();
                        await Task.Delay(100);
                        BTProgressHUD.Dismiss(window1);
                        
                        // Test 2: Disposal during dismiss animation
                        Console.WriteLine("Test 2: Disposal during dismiss animation");
                        var window2 = CreateWindow();
                        window2.RootViewController = new UIViewController();
                        window2.MakeKeyAndVisible();
                        BTProgressHUD.Show(window2, "Test 2");
                        await Task.Delay(100);
                        BTProgressHUD.Dismiss(window2);
                        await Task.Delay(150); // Half way through 0.3s animation
                        window2.Dispose();
                        appWindow.MakeKeyAndVisible();
                        await Task.Delay(200); // Let animation complete
                        
                        // Test 3: Rapid show/dismiss/dispose cycles
                        Console.WriteLine("Test 3: Rapid cycles");
                        for (int i = 0; i < 5; i++)
                        {
                            var window = CreateWindow();
                            window.RootViewController = new UIViewController();
                            window.MakeKeyAndVisible();
                            BTProgressHUD.Show(window, $"Rapid {i}");
                            await Task.Delay(25);
                            BTProgressHUD.Dismiss(window);
                            await Task.Delay(25);
                            window.Dispose();
                            appWindow.MakeKeyAndVisible();
                            await Task.Delay(25);
                        }
                        
                        // Test 4: Force garbage collection
                        Console.WriteLine("Test 4: Force GC");
                        var window4 = CreateWindow();
                        window4.RootViewController = new UIViewController();
                        window4.MakeKeyAndVisible();
                        BTProgressHUD.Show(window4, "GC Test");
                        window4 = null; // Remove reference
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        GC.Collect();
                        appWindow.MakeKeyAndVisible();
                        await Task.Delay(100);
                        // This might cause issues when dismiss tries to access the collected window
                        
                        BTProgressHUD.Dismiss();
                        Console.WriteLine("All tests completed without ObjectDisposedException");
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Console.WriteLine($"SUCCESS: ObjectDisposedException reproduced! {ex.Message}");
                        Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Other exception: {ex.GetType().Name}: {ex.Message}");
                        Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    }
                    finally
                    {
                        appWindow.MakeKeyAndVisible();
                    }
                }, false)
            ];
        }


        public CommandItem[] Items { get; }

        static UIWindow GetActiveWindow()
        {
            var windowScene = UIApplication.SharedApplication.ConnectedScenes
                .OfType<UIWindowScene>()
                .First(scene => scene.ActivationState == UISceneActivationState.ForegroundActive);

            return windowScene.KeyWindow
                ?? windowScene.Windows.First(window => window.WindowLevel == UIWindowLevel.Normal);
        }

        static UIWindow CreateWindow()
        {
            var windowScene = UIApplication.SharedApplication.ConnectedScenes
                .OfType<UIWindowScene>()
                .First(scene => scene.ActivationState == UISceneActivationState.ForegroundActive);

            return new UIWindow(windowScene);
        }

        CommandItem Create(string text, Func<Task> action, bool timedKill) => new CommandItem(
            text,
            colors[Random.Shared.Next(colors.Length)],
            new Command(async () =>
                {
                    try
                    {
                        await action();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }

                    if (timedKill)
                    {
                        KillAfter();
                    }
                }
            )
        );

        CommandItem Create(string text, Action action, bool timedKill) => new CommandItem(
            text,
            colors[Random.Shared.Next(colors.Length)],
            new Command(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
                if (timedKill)
                {
                    KillAfter();
                }
            })
        );

        void KillAfter()
        {
            if (timer != null)
            {
                timer.Invalidate();
            }
            timer = NSTimer.CreateRepeatingTimer(5, delegate
            {
                BTProgressHUD.Dismiss();
                timer.Invalidate();
                timer = null;
            });
            NSRunLoop.Current.AddTimer(timer, NSRunLoopMode.Common);
        }
    }


    public record CommandItem(
        string Text,
        Color Color,
        ICommand Command
    );
}
