using System;
using System.Collections.Generic;

namespace ConsoleForms
{
    /// <summary>
    /// Provides utility methods for managing the console display.
    /// </summary>
    public static class ConsoleManager
    {
        /// <summary>
        /// Draws text at a specific console coordinate with optional colors.
        /// </summary>
        /// <param name="x">The column position (0-based).</param>
        /// <param name="y">The row position (0-based).</param>
        /// <param name="text">The text to draw.</param>
        /// <param name="foregroundColor">The optional foreground color.</param>
        /// <param name="backgroundColor">The optional background color.</param>
        public static void DrawTextAt(int x, int y, string text, ConsoleColor? foregroundColor = null, ConsoleColor? backgroundColor = null)
        {
            var origFg = Console.ForegroundColor;
            var origBg = Console.BackgroundColor;

            if (foregroundColor.HasValue) Console.ForegroundColor = foregroundColor.Value;
            if (backgroundColor.HasValue) Console.BackgroundColor = backgroundColor.Value;

            Console.SetCursorPosition(x, y);
            Console.Write(text);

            Console.ForegroundColor = origFg;
            Console.BackgroundColor = origBg;
        }

        /// <summary>
        /// Clears a rectangular region of the console with blank spaces.
        /// </summary>
        /// <param name="startX">The starting column.</param>
        /// <param name="startY">The starting row.</param>
        /// <param name="width">The width of the region to clear.</param>
        /// <param name="height">The height of the region to clear.</param>
        public static void ClearRegion(int startX, int startY, int width, int height)
        {
            var blankLine = new string(' ', width);
            for (int y = 0; y < height; y++)
            {
                if (startY + y < Console.WindowHeight)
                {
                    Console.SetCursorPosition(startX, startY + y);
                    Console.Write(blankLine);
                }
            }
        }
    }
}
