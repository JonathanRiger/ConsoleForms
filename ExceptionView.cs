using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ConsoleForms
{
    /// <summary>
    /// A view that displays an <see cref="Exception"/> details and provides basic interaction options.
    /// </summary>
    public class ExceptionView
    {
        private readonly Exception _exception;
        private readonly string[] _options = { "OK", "Copy data to clipboard" };

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionView"/> class.
        /// </summary>
        /// <param name="exception">The exception to display.</param>
        public ExceptionView(Exception exception)
        {
            _exception = exception ?? new Exception("Unknown Exception");
        }

        /// <summary>
        /// Shows the exception view synchronously and blocks until the user exits.
        /// </summary>
        public void Show()
        {
            RunExceptionLoop();
        }

        /// <summary>
        /// Shows the exception view asynchronously.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task ShowAsync()
        {
            return Task.Run(() => RunExceptionLoop());
        }

        private void RunExceptionLoop()
        {
            int selectedIndex = 0;
            bool done = false;

            string message = $"[{_exception.GetType().Name}]\n{_exception.Message}";

            int linesForMessage = message.Split('\n').Length;
            int width = Math.Max(50, message.Length + 4); 
            foreach (var opt in _options) width = Math.Max(width, opt.Length + 8);
            width = Math.Min(width, Console.WindowWidth - 2);

            int height = linesForMessage + _options.Length + 4;
            height = Math.Min(height, Console.WindowHeight - 2);

            short startX = (short)((Console.WindowWidth - width) / 2);
            short startY = (short)((Console.WindowHeight - height) / 2);

            var savedScreen = WindowsConsoleInterop.ReadRegion(startX, startY, (short)width, (short)height);
            Console.CursorVisible = false;

            try
            {
                while (!done)
                {
                    Render(startX, startY, width, height, message, selectedIndex);
                    var keyInfo = Console.ReadKey(intercept: true);

                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.UpArrow:
                            selectedIndex--;
                            if (selectedIndex < 0) selectedIndex = _options.Length - 1;
                            break;
                        case ConsoleKey.DownArrow:
                            selectedIndex++;
                            if (selectedIndex >= _options.Length) selectedIndex = 0;
                            break;
                        case ConsoleKey.Enter:
                            if (selectedIndex == 1) // Copy to clipboard
                            {
                                CopyToClipboard(_exception.ToString());
                            }
                            done = true;
                            break;
                        case ConsoleKey.Escape:
                            done = true;
                            break;
                    }
                }
            }
            finally
            {
                WindowsConsoleInterop.WriteRegion(startX, startY, (short)width, (short)height, savedScreen);
                Console.CursorVisible = true;
            }
        }

        private void Render(int x, int y, int width, int height, string message, int selectedIndex)
        {
            var origFg = Console.ForegroundColor;
            var origBg = Console.BackgroundColor;

            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkRed;

            // Box
            for (int i = 0; i < height; i++)
            {
                Console.SetCursorPosition(x, y + i);
                if (i == 0 || i == height - 1)
                    Console.Write("+" + new string('-', width - 2) + "+");
                else
                    Console.Write("|" + new string(' ', width - 2) + "|");
            }

            var msgLines = message.Split('\n');
            int currentY = y + 1;
            foreach (var line in msgLines)
            {
                string truncLine = line.Length > width - 4 ? line.Substring(0, width - 4) : line;
                ConsoleManager.DrawTextAt(x + 2, currentY++, truncLine, ConsoleColor.White, ConsoleColor.DarkRed);
            }

            currentY++; 

            // Draw options
            for (int i = 0; i < _options.Length; i++)
            {
                if (i == selectedIndex)
                {
                    ConsoleManager.DrawTextAt(x + 4, currentY + i, $"> {_options[i]}", ConsoleColor.Black, ConsoleColor.Gray);
                }
                else
                {
                    ConsoleManager.DrawTextAt(x + 4, currentY + i, $"  {_options[i]}", ConsoleColor.White, ConsoleColor.DarkRed);
                }
            }

            Console.ForegroundColor = origFg;
            Console.BackgroundColor = origBg;
        }

        private void CopyToClipboard(string text)
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "clip.exe",
                        RedirectStandardInput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                process.Start();
                process.StandardInput.Write(text);
                process.StandardInput.Close();
                process.WaitForExit();
            }
            catch { }
        }
    }
}
