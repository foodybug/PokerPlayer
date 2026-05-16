using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace PokerPredictor.Capture
{
    public class ScreenCapturer
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetDesktopWindow();

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr hObject, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hObjectSource, int nXSrc, int nYSrc, int dwRop);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        private static extern int GetDIBits(IntPtr hdc, IntPtr hbmp, uint uStartScan, uint cScanLines, [Out] byte[] lpvBits, ref BITMAPINFO lpbi, uint uUsage);

        private const int SRCCOPY = 0x00CC0020;
        private const int DIB_RGB_COLORS = 0;

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth;
            public int biHeight;
            public ushort biPlanes;
            public ushort biBitCount;
            public uint biCompression;
            public uint biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public uint biClrUsed;
            public uint biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public uint[] bmiColors;
        }

        /// <summary>
        /// Captures a specific region of the desktop screen and returns it as a Texture2D.
        /// Ensure to Destroy() the returned Texture2D when done to prevent memory leaks.
        /// </summary>
        public static Texture2D CaptureRegion(int x, int y, int width, int height)
        {
            IntPtr desktopWindow = GetDesktopWindow();
            IntPtr windowDC = GetWindowDC(desktopWindow);
            IntPtr memDC = CreateCompatibleDC(windowDC);
            IntPtr memBmp = CreateCompatibleBitmap(windowDC, width, height);
            IntPtr oldBmp = SelectObject(memDC, memBmp);

            // Copy from screen to memory DC
            BitBlt(memDC, 0, 0, width, height, windowDC, x, y, SRCCOPY);

            // Setup BITMAPINFO
            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            bmi.bmiHeader.biWidth = width;
            bmi.bmiHeader.biHeight = height; // positive means bottom-up, which is fine, but we will have to flip it or just handle it in Texture2D
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32; // 32 bits per pixel (BGRA)
            bmi.bmiHeader.biCompression = 0; // BI_RGB
            bmi.bmiHeader.biSizeImage = (uint)(width * height * 4);

            byte[] bits = new byte[bmi.bmiHeader.biSizeImage];

            // Get bits
            GetDIBits(memDC, memBmp, 0, (uint)height, bits, ref bmi, DIB_RGB_COLORS);

            // Cleanup GDI objects
            SelectObject(memDC, oldBmp);
            DeleteObject(memBmp);
            DeleteDC(memDC);
            ReleaseDC(desktopWindow, windowDC);

            // Convert BGRA to RGBA (Texture2D expects RGBA in Unity)
            for (int i = 0; i < bits.Length; i += 4)
            {
                byte b = bits[i];
                // bits[i+1] is G, which is fine
                byte r = bits[i + 2];
                // bits[i+3] is A, which is fine
                
                bits[i] = r;
                bits[i + 2] = b;
                bits[i + 3] = 255; // Set alpha to fully opaque
            }

            // Create Unity Texture2D
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.LoadRawTextureData(bits);
            tex.Apply();

            return tex;
        }
    }
}
