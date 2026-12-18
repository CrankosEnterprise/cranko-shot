using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;

namespace ShotMind.Core.Services;

/// <summary>
/// Aplica acabamento translúcido nativo do Windows (Acrylic / Mica via DWM) e barra de título escura,
/// eliminando a borda/barra superior branca padrão do Win32 em janelas WPF (Windows 10 e Windows 11).
/// </summary>
public static class WindowBackdropService
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWA_BORDER_COLOR = 34;
    private const int DWMWA_CAPTION_COLOR = 35;
    private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

    private const int DWMWCP_ROUND = 2;
    private const int DWMSBT_NONE = 1;
    private const int DWMSBT_MAINWINDOW = 2;       // Mica
    private const int DWMSBT_TRANSIENTWINDOW = 3;  // Acrylic (vidro fosco translúcido)

    private const uint DarkCaptionColor = 0x0014100E; // COLORREF 0x00BBGGRR (#0E1014)
    private const uint DarkBorderColor = 0x00342A28;  // COLORREF sutil escuro

    [StructLayout(LayoutKind.Sequential)]
    private struct Margins
    {
        public int Left;
        public int Right;
        public int Top;
        public int Bottom;
    }

    private enum AccentState
    {
        ACCENT_DISABLED = 0,
        ACCENT_ENABLE_BLURBEHIND = 3,
        ACCENT_ENABLE_ACRYLICBLURBEHIND = 4
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy
    {
        public AccentState AccentState;
        public uint AccentFlags;
        public uint GradientColor; // 0xAABBGGRR
        public uint AnimationId;
    }

    private enum WindowCompositionAttribute
    {
        WCA_ACCENT_POLICY = 19
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowCompositionAttributeData
    {
        public WindowCompositionAttribute Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("dwmapi.dll")]
    private static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref Margins margins);

    [DllImport("user32.dll")]
    private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

    /// <summary>
    /// Verifica se "Efeitos de transparência" está ativado nas configurações do Windows.
    /// </summary>
    public static bool IsWindowsTransparencyEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false);
            object? val = key?.GetValue("EnableTransparency");
            if (val is int intVal) return intVal == 1;
        }
        catch { }
        return true;
    }

    /// <summary>
    /// Aplica barra de título escura nativa + cantos arredondados (sem alterar o fundo da janela).
    /// </summary>
    public static void ApplyDarkTitleBar(Window window)
    {
        if (window == null) return;

        void Apply()
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(window).Handle;
                if (hwnd == IntPtr.Zero) return;

                SetDarkModeAttributes(hwnd, includeCaptionColor: true);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Não foi possível aplicar barra de título escura: {ex.Message}");
            }
        }

        if (new WindowInteropHelper(window).Handle != IntPtr.Zero)
        {
            Apply();
        }
        else
        {
            window.SourceInitialized += (_, _) => Apply();
        }
    }

    /// <summary>
    /// Aplica fundo translúcido estilo vidro fosco (Windows 11 Acrylic via DWM ou fallback Acrylic no Windows 10)
    /// e modo escuro completo na janela inteira, incluindo a área da barra de título.
    /// </summary>
    public static void ApplyTranslucentBackdrop(Window window)
    {
        if (window == null) return;

        void Apply()
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(window).Handle;
                if (hwnd == IntPtr.Zero) return;

                SetDarkModeAttributes(hwnd, includeCaptionColor: false);

                bool transparencyOn = IsWindowsTransparencyEnabled();
                var source = HwndSource.FromHwnd(hwnd);

                if (transparencyOn)
                {
                    if (source?.CompositionTarget != null)
                    {
                        source.CompositionTarget.BackgroundColor = Colors.Transparent;
                    }

                    // Estende a moldura DWM por toda a janela para o vidro translúcido aparecer em toda a superfície
                    var margins = new Margins { Left = -1, Right = -1, Top = -1, Bottom = -1 };
                    DwmExtendFrameIntoClientArea(hwnd, ref margins);

                    // Windows 11 22H2+ (build 22621+): Acrylic nativo do DWM (DWMSBT_TRANSIENTWINDOW = 3)
                    int acrylic = DWMSBT_TRANSIENTWINDOW;
                    int hr = DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref acrylic, sizeof(int));

                    if (hr != 0)
                    {
                        // Tenta Mica (DWMSBT_MAINWINDOW = 2)
                        int mica = DWMSBT_MAINWINDOW;
                        hr = DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref mica, sizeof(int));
                    }

                    if (hr != 0)
                    {
                        // Fallback para Windows 10 / Windows 11 21H2: SetWindowCompositionAttribute (Acrylic)
                        TryApplyWin10Acrylic(hwnd, gradientColorAbgr: 0x8C120E0D);
                    }
                }
                else
                {
                    int none = DWMSBT_NONE;
                    DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref none, sizeof(int));
                    SetDarkModeAttributes(hwnd, includeCaptionColor: true);
                }
            }
            catch (Exception ex)
            {
                Logger.Warn($"Aviso ao aplicar backdrop translúcido: {ex.Message}");
            }
        }

        if (new WindowInteropHelper(window).Handle != IntPtr.Zero)
        {
            Apply();
        }
        else
        {
            window.SourceInitialized += (_, _) => Apply();
        }
    }

    private static void SetDarkModeAttributes(IntPtr hwnd, bool includeCaptionColor)
    {
        int dark = 1;
        int hr = DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));
        if (hr != 0)
        {
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, ref dark, sizeof(int));
        }

        int round = DWMWCP_ROUND;
        DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref round, sizeof(int));

        int border = unchecked((int)DarkBorderColor);
        DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref border, sizeof(int));

        if (includeCaptionColor)
        {
            int caption = unchecked((int)DarkCaptionColor);
            DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref caption, sizeof(int));
        }
    }

    private static void TryApplyWin10Acrylic(IntPtr hwnd, uint gradientColorAbgr)
    {
        try
        {
            var accent = new AccentPolicy
            {
                AccentState = AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND,
                AccentFlags = 2,
                GradientColor = gradientColorAbgr,
                AnimationId = 0
            };

            int size = Marshal.SizeOf(accent);
            IntPtr ptr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.StructureToPtr(accent, ptr, false);
                var data = new WindowCompositionAttributeData
                {
                    Attribute = WindowCompositionAttribute.WCA_ACCENT_POLICY,
                    Data = ptr,
                    SizeOfData = size
                };
                SetWindowCompositionAttribute(hwnd, ref data);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
        catch { }
    }
}
