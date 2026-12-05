using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel.Core;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.ViewManagement;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Windows.UI.Xaml.Media.Animation;

namespace App3.SettingsPages
{
    public sealed partial class SettingsNav : Page
    {
        public static MainPage Browser
        {
            get { return (Window.Current.Content as Frame)?.Content as MainPage; }
        }

        public SettingsNav()
        {
            this.InitializeComponent();
            var CoreTitleBar = CoreApplication.GetCurrentView().TitleBar;
            CoreTitleBar.ExtendViewIntoTitleBar = true;
            ApplicationViewTitleBar TitleBar = ApplicationView.GetForCurrentView().TitleBar;
            TitleBar.ButtonBackgroundColor = Colors.Transparent;
            TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            Window.Current.SetTitleBar(AppTitleBar);

            ContentFrame.Navigate(typeof(SettingsPages.Appearance));
            SettingsNavigationView.SelectedItem = NavAppearanceItem;
        }

        private void SettingsNavigationView_ItemInvoked(Microsoft.UI.Xaml.Controls.NavigationView sender, Microsoft.UI.Xaml.Controls.NavigationViewItemInvokedEventArgs args)
        {
            var item = args.InvokedItemContainer as Microsoft.UI.Xaml.Controls.NavigationViewItem;
            var destination = item?.Tag as string;

            switch (destination)
            {
                case "Appearance":
                    ContentFrame.Navigate(typeof(SettingsPages.Appearance), null, new SuppressNavigationTransitionInfo());
                    break;
                case "Browse":
                    ContentFrame.Navigate(typeof(SettingsPages.Browse), null, new SuppressNavigationTransitionInfo());
                    break;
                case "File":
                    ContentFrame.Navigate(typeof(SettingsPages.File), null, new SuppressNavigationTransitionInfo());
                    break;
                case "About":
                    ContentFrame.Navigate(typeof(SettingsPages.About), null, new SuppressNavigationTransitionInfo());
                    break;
            }

            SettingsNavigationView.IsPaneOpen = false;
        }

        double vTX = 0, dTT = 0, lTT = 0;

        private void Grid_ManipulationStarted(object sender, ManipulationStartedRoutedEventArgs e)
        {
            lTT = 0;
            vTX = 0;
            dTT = 0;
        }

        private void Grid_ManipulationDelta(object sender, ManipulationDeltaRoutedEventArgs e)
        {
            if (lTT != 0)
                dTT = (DateTime.Now.Millisecond) - lTT;
            lTT = (DateTime.Now.Millisecond);
            vTX = e.Delta.Translation.X;
        }

        private void Grid_ManipulationCompleted(object sender, ManipulationCompletedRoutedEventArgs e)
        {
            if (vTX / dTT >= 0.5 && e.PointerDeviceType != Windows.Devices.Input.PointerDeviceType.Mouse)
            {
                Browser.SettingsBack_Click(null, null);
            }
            else
            {

            }
        }
    }
}
