using System;
using System.Runtime.InteropServices;

namespace ConsoleForms
{
    internal static class WindowsConsoleInterop
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadConsoleOutput(
            IntPtr hConsoleOutput,
            [Out] CHAR_INFO[] lpBuffer,
            COORD dwBufferSize,
            COORD dwBufferCoord,
            ref SMALL_RECT lpReadRegion);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteConsoleOutput(
            IntPtr hConsoleOutput,
            CHAR_INFO[] lpBuffer,
            COORD dwBufferSize,
            COORD dwBufferCoord,
            ref SMALL_RECT lpWriteRegion);

        private const int STD_OUTPUT_HANDLE = -11;

        [StructLayout(LayoutKind.Sequential)]
        public struct COORD
        {
            public short X;
            public short Y;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct CHAR_INFO
        {
            [FieldOffset(0)]
            public char UnicodeChar;
            [FieldOffset(0)]
            public char AsciiChar;
            [FieldOffset(2)]
            public ushort Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SMALL_RECT
        {
            public short Left;
            public short Top;
            public short Right;
            public short Bottom;
        }

        public static CHAR_INFO[] ReadRegion(short x, short y, short width, short height)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return new CHAR_INFO[width * height];

            IntPtr handle = GetStdHandle(STD_OUTPUT_HANDLE);
            CHAR_INFO[] buffer = new CHAR_INFO[width * height];
            COORD size = new COORD { X = width, Y = height };
            COORD coord = new COORD { X = 0, Y = 0 };
            SMALL_RECT rect = new SMALL_RECT { Left = x, Top = y, Right = (short)(x + width - 1), Bottom = (short)(y + height - 1) };

            ReadConsoleOutput(handle, buffer, size, coord, ref rect);
            return buffer;
        }

        public static void WriteRegion(short x, short y, short width, short height, CHAR_INFO[] buffer)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || buffer == null || buffer.Length == 0)
                return;

            IntPtr handle = GetStdHandle(STD_OUTPUT_HANDLE);
            COORD size = new COORD { X = width, Y = height };
            COORD coord = new COORD { X = 0, Y = 0 };
            SMALL_RECT rect = new SMALL_RECT { Left = x, Top = y, Right = (short)(x + width - 1), Bottom = (short)(y + height - 1) };

            WriteConsoleOutput(handle, buffer, size, coord, ref rect);
        }
    }
}
