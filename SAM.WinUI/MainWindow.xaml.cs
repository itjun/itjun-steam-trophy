/* Copyright (c) 2024 Rick (rick 'at' gibbed 'dot' us)
 *
 * This software is provided 'as-is', without any express or implied
 * warranty. In no event will the authors be held liable for any damages
 * arising from the use of this software.
 *
 * Permission is granted to anyone to use this software for any purpose,
 * including commercial applications, and to alter and redistribute it
 * freely, subject to the following restrictions:
 *
 * 1. The origin of this software must not be misrepresented; you must not
 *    claim that you wrote the original software. If you use this software
 *    in a product, an acknowledgment in the product documentation would be
 *    appreciated but is not required.
 *
 * 2. Altered source versions must be plainly marked as such, and must not
 *    be misrepresented as being the original software.
 *
 * 3. This notice may not be removed or altered from any source
 *    distribution.
 */

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SAM.WinUIApp.Services;
using SAM.WinUIApp.ViewModels;
using SAM.WinUIApp.Views.Pages;

namespace SAM.WinUIApp
{
    public sealed partial class MainWindow : Window
    {
        private readonly MainViewModel _MainViewModel;
        private readonly SettingsService _SettingsService;
        private readonly ThemeService _ThemeService;
        private readonly UpdateService _UpdateService;

        public MainWindow(
            MainViewModel mainViewModel,
            SettingsService settingsService,
            ThemeService themeService,
            UpdateService updateService)
        {
            this._MainViewModel = mainViewModel;
            this._SettingsService = settingsService;
            this._ThemeService = themeService;
            this._UpdateService = updateService;

            this.InitializeComponent();

            this.Title = "Steam 成就管理器";
            this.ExtendsContentIntoTitleBar = true;

            this.SetTitleBar(this.TitleBar);
            this.ContentFrame.IsNavigationStackEnabled = false;

            // 初始页：游戏库。
            this.ContentFrame.Navigate(typeof(GameLibraryPage), mainViewModel);

            // 未保存更改时拦截窗口关闭（AppWindow.Closing deferral + 异步确认）。
            this.AppWindow.Closing += this.OnAppWindowClosing;
        }

        private bool _SkipCloseInterception;

        /// <summary>
        /// 未保存更改时拦截窗口关闭：AppWindowClosingEventArgs 无 deferral，
        /// 用"先 Cancel 再异步确认、确认后置跳过标志二次关闭"的标准模式。
        /// </summary>
        private async void OnAppWindowClosing(AppWindow sender, AppWindowClosingEventArgs args)
        {
            if (this._SkipCloseInterception == true)
            {
                return;
            }

            if (this._MainViewModel.CurrentView is not GameDetailViewModel detail || detail.HasChanges == false)
            {
                return;
            }

            args.Cancel = true;

            if (await detail.ConfirmLeaveAsync() == true)
            {
                detail.Dispose();
                this._SkipCloseInterception = true;
                this.Close();
            }
        }

        private void OnNavigationSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItemContainer?.Tag is not string tag)
            {
                return;
            }

            switch (tag)
            {
                case "library":
                    if (this.ContentFrame.CurrentSourcePageType != typeof(GameLibraryPage))
                    {
                        this.ContentFrame.Navigate(typeof(GameLibraryPage), this._MainViewModel);
                    }

                    break;

                case "settings":
                    if (this.ContentFrame.CurrentSourcePageType != typeof(SettingsPage))
                    {
                        this.ContentFrame.Navigate(
                            typeof(SettingsPage), (this._SettingsService, this._ThemeService, this._UpdateService));
                    }

                    break;
            }
        }
    }
}
