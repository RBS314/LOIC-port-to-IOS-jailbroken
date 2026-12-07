using System;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using Foundation;
using UIKit;

namespace MyPortedApp
{
    public class Program
    {
        [DllImport("libc")]
        static extern int setuid(uint uid);

        [DllImport("libc")]
        static extern int setgid(uint gid);

        static void Main(string[] args)
        {
            setuid(0);
            setgid(0);
            UIApplication.Main(args, null, typeof(AppDelegate));
        }
    }

    [Register("AppDelegate")]
    public class AppDelegate : UIApplicationDelegate
    {
        public override UIWindow? Window { get; set; }

        public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
        {
            Window = new UIWindow(UIScreen.MainScreen.Bounds);
            Window.RootViewController = new UINavigationController(new MainViewController());
            Window.MakeKeyAndVisible();
            return true;
        }
    }

    public class MainViewController : UIViewController
    {
        UITextView logView = null!;
        HttpClient unrestrictedClient = null!;

        [DllImport("libc")]
        static extern uint getuid();

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Title = "My Ported App";
            View!.BackgroundColor = UIColor.SystemBackground;

            // Unrestricted raw-socket HTTPS client (bypasses Apple NSURLSession)
            var handler = new SocketsHttpHandler
            {
                SslOptions = new SslClientAuthenticationOptions
                {
                    RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true,
                    EnabledSslProtocols = SslProtocols.None
                },
                AllowAutoRedirect = true,
                UseCookies = true,
                AutomaticDecompression = DecompressionMethods.All
            };
            unrestrictedClient = new HttpClient(handler);

            var runBtn = new UIButton(UIButtonType.System)
            {
                Frame = new CoreGraphics.CGRect(20, 110, View.Bounds.Width - 40, 50),
                BackgroundColor = UIColor.SystemBlue
            };
            runBtn.SetTitle("Run Action", UIControlState.Normal);
            runBtn.SetTitleColor(UIColor.White, UIControlState.Normal);
            runBtn.Layer.CornerRadius = 10;

            logView = new UITextView(new CoreGraphics.CGRect(20, 180, View.Bounds.Width - 40, View.Bounds.Height - 220))
            {
                Editable = false,
                Font = UIFont.FromName("Menlo", 12),
                Text = $"Running as UID: {getuid()}\nUnrestricted HTTP/Wi-Fi ready.\n"
            };

            runBtn.TouchUpInside += async (s, e) =>
            {
                logView.Text += "Running task...\n";
                // TODO: Paste your decompiled C# logic here (use unrestrictedClient for HTTPS)
            };

            View.AddSubview(runBtn);
            View.AddSubview(logView);
        }
    }
}
