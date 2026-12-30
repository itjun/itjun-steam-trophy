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

using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using SAM.Core;
using Velopack;
using WinRT;

namespace SAM.WinUIApp
{
    /// <summary>
    /// 自定义入口（csproj DisableXamlGeneratedMain）：Velopack 钩子必须最先于
    /// Main 执行（安装/更新/卸载短命令与启动时应用待更新包），其余按
    /// WinUI 3 未打包应用的标准引导（等价 XAML 生成版 Main）。
    /// </summary>
    public static class Program
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int MessageBoxW(IntPtr window, string text, string caption, uint type);

        [STAThread]
        static int Main()
        {
            VelopackApp.Build().Run();

            if (!WindowsSupport.IsSupported())
            {
                Program.MessageBoxW(IntPtr.Zero, WindowsSupport.Requirement, "Steam 成就管理器", 0x10);
                return 1;
            }

            ComWrappersSupport.InitializeComWrappers();
            Application.Start(p =>
            {
                var context = new DispatcherQueueSynchronizationContext(
                    DispatcherQueue.GetForCurrentThread());
                SynchronizationContext.SetSynchronizationContext(context);
                _ = new App();
            });
            return 0;
        }
    }
}
