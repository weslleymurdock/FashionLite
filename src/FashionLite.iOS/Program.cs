using System;
using UIKit;
using FashionLite.Core;
namespace FashionLite.iOS
{
    internal class Program : UIResponder, IUIApplicationDelegate, IUIWindowSceneDelegate
    {
        private static MainGame game;

        static void Main(string[] args)
        {
            UIApplication.Main(args, null, typeof(Program));
        }

        public UISceneConfiguration GetConfiguration(UIApplication application, UISceneSession connectingSceneSession, UISceneConnectionOptions options)
        {
            var configuration = new UISceneConfiguration("Default Configuration", connectingSceneSession.Role);
            configuration.DelegateType = typeof(Program);
            return configuration;
        }

        public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
        {
            if (scene is not UIWindowScene windowScene)
                return;

            bool firstRun = game == null;
            if (firstRun)
                game = new MainGame();

            game.Services.GetService<UIWindow>().WindowScene = windowScene;

            if (firstRun)
                game.Run();
        }
    }
}
