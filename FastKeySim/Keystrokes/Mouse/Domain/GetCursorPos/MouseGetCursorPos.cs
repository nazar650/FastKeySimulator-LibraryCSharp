using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace FastKeySimulator.Keystrokes.Mouse.Domain.GetCursorPos
{
    internal class MouseGetCursorPos
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);
        public (int X, int Y) GetCursorPosition()
        {
            POINT point;
            GetCursorPos(out point);
            return (point.X, point.Y);
        }
    }
}
