using System;
using Windows.Graphics.Printing;

public class Test
{
    public void Run(IntPtr hwnd)
    {
        var pm = WinRT.Interop.PrintManagerInterop.GetForWindow(hwnd);
    }
}
