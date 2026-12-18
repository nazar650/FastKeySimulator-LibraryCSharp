using FastKeySimulator.Structure.DwFlags.Mouse;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using static FastKeySimulator.Structure.Input.Input;
using static FastKeySimulator.Mouse;
namespace FastKeySimulator.Keystrokes.Mouse.Domain.Click
{
    
    internal class MouseClick
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, [In] INPUT[] pInputs, int cbSize);
        private static readonly int InputSize = Marshal.SizeOf<INPUT>();
        private uint? flagUpHeld;
        INPUT[] mouse = new INPUT[2];
        public MouseClick()
        {
            mouse[0].type = 0;
            mouse[1].type = 0;
        }
        public void Click(string nameKey,bool Hold)
        {
            var(flagDown, flagUp) = GetMouseFlags(nameKey);
            if(flagDown == 0)
                return;
            if (flagUpHeld.HasValue)
                ClickRelease();
            mouse[0].U.mi.dwFlags = flagDown;
            if (!Hold)
            {
                mouse[1].U.mi.dwFlags = flagUp;
                SendInput((uint)mouse.Length, mouse, InputSize);
            }
            else
            {
                flagUpHeld = flagUp;
                SendInput(1, mouse, InputSize);
            }
        }
        public void ClickRelease()
        {
            if (flagUpHeld == null)
                return;

            mouse[0].U.mi.dwFlags =flagUpHeld.Value;

            SendInput(1, mouse, InputSize);

            flagUpHeld = null;
        }
        private static (uint flagDown, uint flagUp) GetMouseFlags(string nameKey)
        {
            return nameKey switch
            {
            Left => (DwFlagsMouse.MOUSEEVENTF_LEFTDOWN, DwFlagsMouse.MOUSEEVENTF_LEFTUP),
            Right => (DwFlagsMouse.MOUSEEVENTF_RIGHTDOWN, DwFlagsMouse.MOUSEEVENTF_RIGHTUP),
            Middle => (DwFlagsMouse.MOUSEEVENTF_MIDDLEDOWN, DwFlagsMouse.MOUSEEVENTF_MIDDLEUP),
                _ => (0, 0)
            };
        }
    }

}