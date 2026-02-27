using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConsoleForms
{
    /// <summary>
    /// A view that displays a simple message prompt and a set of selectable options.
    /// </summary>
    public class Prompt
    {
        private readonly string _message;
        private readonly List<string> _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="Prompt"/> class.
        /// </summary>
        /// <param name="message">The message to display in the prompt.</param>
        /// <param name="options">The list of options to display.</param>
        public Prompt(string message, IEnumerable<string> options)
        {
            _message = message ?? string.Empty;
            _options = new List<string>(options);
            if (_options.Count == 0) _options.Add("OK"); // Default
        }

        /// <summary>
        /// Shows the prompt synchronously.
        /// </summary>
        /// <returns>The string value of the selected option.</returns>
        public string Show()
        {
            return RunPromptLoop();
        }

        /// <summary>
        /// Shows the prompt asynchronously.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains the string value of the selected option.</returns>
        public Task<string> ShowAsync()
        {
            return Task.Run(() => RunPromptLoop());
        }

        private string RunPromptLoop()
        {
            int selectedIndex = 0;
            bool done = false;

            int linesForMessage = _message.Split('\n').Length;
            int width = Math.Max(40, _message.Length + 4); 
            foreach (var opt in _options) width = Math.Max(width, opt.Length + 8);
            width = Math.Min(width, Console.WindowWidth - 2);

            int height = linesForMessage + _options.Count + 4;
            height = Math.Min(height, Console.WindowHeight - 2);

            short startX = (short)((Console.WindowWidth - width) / 2);
            short startY = (short)((Console.WindowHeight - height) / 2);

            // Save underlying screen
            var savedScreen = WindowsConsoleInterop.ReadRegion(startX, startY, (short)width, (short)height);
            Console.CursorVisible = false;

            try
            {
                while (!done)
                {
                    Render(startX, startY, width, height, selectedIndex);
                    var keyInfo = Console.ReadKey(intercept: true);

                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.UpArrow:
                            selectedIndex--;
                            if (selectedIndex < 0) selectedIndex = _options.Count - 1;
                            break;
                        case ConsoleKey.DownArrow:
                            selectedIndex++;
                            if (selectedIndex >= _options.Count) selectedIndex = 0;
                            break;
                        case ConsoleKey.Enter:
                            done = true;
                            break;
                    }
                }
            }
            finally
            {
                // Restore underlying screen
                WindowsConsoleInterop.WriteRegion(startX, startY, (short)width, (short)height, savedScreen);
                Console.CursorVisible = true;
            }

            return _options[selectedIndex];
        }

        private void Render(int x, int y, int width, int height, int selectedIndex)
        {
            var origFg = Console.ForegroundColor;
            var origBg = Console.BackgroundColor;

            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkBlue;

            // Draw box
            for (int i = 0; i < height; i++)
            {
                Console.SetCursorPosition(x, y + i);
                if (i == 0 || i == height - 1)
                {
                    Console.Write(new string('-', width));
                }
                else
                {
                    Console.Write("|" + new string(' ', width - 2) + "|");
                }
            }

            // Draw message
            var msgLines = _message.Split('\n');
            int currentY = y + 1;
            foreach (var line in msgLines)
            {
                string truncLine = line.Length > width - 4 ? line.Substring(0, width - 4) : line;
                ConsoleManager.DrawTextAt(x + 2, currentY++, truncLine, ConsoleColor.White, ConsoleColor.DarkBlue);
            }

            currentY++; // space before options

            // Draw options
            for (int i = 0; i < _options.Count; i++)
            {
                if (i == selectedIndex)
                {
                    ConsoleManager.DrawTextAt(x + 4, currentY + i, $"> {_options[i]}", ConsoleColor.Black, ConsoleColor.Gray);
                }
                else
                {
                    ConsoleManager.DrawTextAt(x + 4, currentY + i, $"  {_options[i]}", ConsoleColor.White, ConsoleColor.DarkBlue);
                }
            }

            Console.ForegroundColor = origFg;
            Console.BackgroundColor = origBg;
        }
    }
}
