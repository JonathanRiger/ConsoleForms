using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConsoleForms
{
    /// <summary>
    /// A view that displays a full-screen menu of selectable options.
    /// </summary>
    public class SelectionMenu
    {
        private readonly List<string> _options;
        private string _title;

        /// <summary>
        /// Initializes a new instance of the <see cref="SelectionMenu"/> class.
        /// </summary>
        /// <param name="options">The collection of options to select from.</param>
        /// <param name="title">An optional title to display above the menu.</param>
        public SelectionMenu(IEnumerable<string> options, string title = "")
        {
            _options = new List<string>(options);
            _title = title;
        }

        /// <summary>
        /// Shows the selection menu synchronously.
        /// </summary>
        /// <returns>The string value of the selected option.</returns>
        public string Show()
        {
            return RunMenuLoop();
        }

        /// <summary>
        /// Shows the selection menu asynchronously.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains the string value of the selected option.</returns>
        public Task<string> ShowAsync()
        {
            return Task.Run(() => RunMenuLoop());
        }

        private string RunMenuLoop()
        {
            int selectedIndex = 0;
            bool done = false;

            Console.CursorVisible = false;

            while (!done)
            {
                Render(selectedIndex);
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

            Console.CursorVisible = true;
            return _options[selectedIndex];
        }

        private void Render(int selectedIndex)
        {
            Console.Clear();

            if (!string.IsNullOrEmpty(_title))
            {
                Console.WriteLine(_title);
                Console.WriteLine(new string('-', _title.Length));
            }

            for (int i = 0; i < _options.Count; i++)
            {
                if (i == selectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.WriteLine($"> {_options[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {_options[i]}");
                }
            }
        }
    }
}
