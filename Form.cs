using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleForms
{
    /// <summary>
    /// A view that presents a collection of fields for the user to fill out.
    /// </summary>
    public class Form
    {
        private readonly List<FormField> _fields;
        private readonly string _title;

        /// <summary>
        /// Initializes a new instance of the <see cref="Form"/> class.
        /// </summary>
        /// <param name="fields">The collection of <see cref="FormField"/> objects to display.</param>
        /// <param name="title">An optional title for the form.</param>
        public Form(IEnumerable<FormField> fields, string title = "Form")
        {
            _fields = new List<FormField>(fields);
            _title = title;
        }

        /// <summary>
        /// Shows the form synchronously.
        /// </summary>
        /// <returns>A <see cref="FormResult"/> indicating success or cancellation, along with collected values.</returns>
        public FormResult Show()
        {
            return RunFormLoop();
        }

        /// <summary>
        /// Shows the form asynchronously.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a <see cref="FormResult"/>.</returns>
        public Task<FormResult> ShowAsync()
        {
            return Task.Run(() => RunFormLoop());
        }

        private FormResult RunFormLoop()
        {
            int selectedIndex = 0;
            bool done = false;
            int scrollOffset = 0;
            string? globalError = null;

            Console.CursorVisible = true;

            while (!done)
            {
                var lines = BuildFormLines(selectedIndex, globalError);

                if (selectedIndex < scrollOffset)
                    scrollOffset = selectedIndex;
                
                // Adjust scroll dynamically if there's too many lines.
                // This is a simplified scrolling that just makes sure the selected field is visible
                
                Render(lines, scrollOffset);

                // We calculate where the cursor should be for the selected item's text
                var cursorPosition = CalculateCursorPosition(lines, selectedIndex, scrollOffset);
                if (cursorPosition.Y >= 0 && cursorPosition.Y < Console.WindowHeight)
                {
                    Console.SetCursorPosition(cursorPosition.X, cursorPosition.Y);
                }

                var keyInfo = Console.ReadKey(intercept: true);
                
                globalError = null;

                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        if (selectedIndex > 0)
                            selectedIndex--;
                        break;
                    case ConsoleKey.DownArrow:
                        if (selectedIndex < _fields.Count - 1)
                            selectedIndex++;
                        break;
                    case ConsoleKey.LeftArrow:
                        if (_fields[selectedIndex].IsMultipleChoice)
                        {
                            var opts = _fields[selectedIndex].Options!;
                            int idx = opts.IndexOf(_fields[selectedIndex].Value);
                            if (idx <= 0) idx = opts.Count - 1;
                            else idx--;
                            _fields[selectedIndex].Value = opts[idx];
                        }
                        break;
                    case ConsoleKey.RightArrow:
                        if (_fields[selectedIndex].IsMultipleChoice)
                        {
                            var opts = _fields[selectedIndex].Options!;
                            int idx = opts.IndexOf(_fields[selectedIndex].Value);
                            if (idx >= opts.Count - 1 || idx < 0) idx = 0;
                            else idx++;
                            _fields[selectedIndex].Value = opts[idx];
                        }
                        break;
                    case ConsoleKey.Enter:
                        // Validate all
                        bool allValid = true;
                        foreach (var f in _fields)
                        {
                            if (f.Validator != null)
                            {
                                var v = f.Validator(f.Value);
                                if (!v.IsValid)
                                {
                                    allValid = false;
                                    selectedIndex = _fields.IndexOf(f);
                                    break;
                                }
                            }
                        }

                        if (allValid)
                        {
                            return FormResult.Success(_fields.ToDictionary(f => f.Name, f => f.Value));
                        }
                        break;
                    case ConsoleKey.Escape:
                        return FormResult.Cancelled();
                    case ConsoleKey.Backspace:
                        if (!_fields[selectedIndex].IsMultipleChoice && _fields[selectedIndex].Value.Length > 0)
                        {
                            _fields[selectedIndex].Value = _fields[selectedIndex].Value.Substring(0, _fields[selectedIndex].Value.Length - 1);
                        }
                        break;
                    default:
                        if (!_fields[selectedIndex].IsMultipleChoice && !char.IsControl(keyInfo.KeyChar))
                        {
                            _fields[selectedIndex].Value += keyInfo.KeyChar;
                        }
                        break;
                }
            }

            return FormResult.Cancelled();
        }

        private class RenderLine
        {
            public string Text { get; set; } = string.Empty;
            public ConsoleColor Fg { get; set; } = ConsoleColor.White;
            public ConsoleColor Bg { get; set; } = ConsoleColor.Black;
            public int FieldIndex { get; set; } = -1;
            public bool IsValueLine { get; set; } = false;
        }

        private List<RenderLine> BuildFormLines(int selectedIndex, string? globalError)
        {
            var lines = new List<RenderLine>();
            int maxWidth = Console.WindowWidth - 2;

            lines.Add(new RenderLine { Text = _title, Fg = ConsoleColor.Cyan });
            lines.Add(new RenderLine { Text = new string('=', _title.Length > 0 ? _title.Length : 10), Fg = ConsoleColor.Cyan });
            lines.Add(new RenderLine { Text = "" });

            if (!string.IsNullOrEmpty(globalError))
            {
                var errLines = WrapText(globalError, maxWidth);
                foreach (var el in errLines)
                    lines.Add(new RenderLine { Text = el, Fg = ConsoleColor.Red });
                lines.Add(new RenderLine { Text = "" });
            }

            for (int i = 0; i < _fields.Count; i++)
            {
                var f = _fields[i];
                bool isSelected = (i == selectedIndex);

                ConsoleColor fg = isSelected ? ConsoleColor.Black : ConsoleColor.White;
                ConsoleColor bg = isSelected ? ConsoleColor.Gray : ConsoleColor.Black;

                // Ensure a default value for multiple choice if currently empty or invalid
                if (f.IsMultipleChoice && (string.IsNullOrEmpty(f.Value) || !f.Options!.Contains(f.Value)))
                {
                    f.Value = f.Options![0];
                }

                // Name & Description
                string header = f.Name + (string.IsNullOrEmpty(f.Description) ? "" : $" ({f.Description})");
                foreach (var hl in WrapText(header, maxWidth))
                    lines.Add(new RenderLine { Text = hl, Fg = fg, Bg = bg, FieldIndex = i });

                // Value
                string displayVal = f.IsSecret ? new string('*', f.Value.Length) : f.Value;
                string valuePrompt;
                
                if (f.IsMultipleChoice)
                {
                    valuePrompt = isSelected ? $"[ < {displayVal} > ]" : $"[   {displayVal}   ]";
                }
                else
                {
                    valuePrompt = isSelected ? $"[{displayVal}_]" : $"[{displayVal}]";
                }

                foreach (var vl in WrapText(valuePrompt, maxWidth))
                    lines.Add(new RenderLine { Text = vl, Fg = isSelected ? ConsoleColor.Cyan : ConsoleColor.DarkGray, Bg = ConsoleColor.Black, FieldIndex = i, IsValueLine = true });

                if (f.Validator != null)
                {
                    var validationResult = f.Validator(f.Value);
                    if (!validationResult.IsValid)
                    {
                        foreach (var el in WrapText(validationResult.ErrorMessage, maxWidth))
                            lines.Add(new RenderLine { Text = el, Fg = ConsoleColor.Red, Bg = ConsoleColor.Black, FieldIndex = i });
                    }
                }

                lines.Add(new RenderLine { Text = "" }); // Spacing
            }

            // Footer
            lines.Add(new RenderLine { Text = "Press [Enter] to submit, [Esc] to cancel.", Fg = ConsoleColor.DarkYellow });

            return lines;
        }

        private (int X, int Y) CalculateCursorPosition(List<RenderLine> lines, int selectedIndex, int scrollOffset)
        {
            // Find the last line belonging to the selected index that is a value line
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                if (lines[i].FieldIndex == selectedIndex && lines[i].IsValueLine)
                {
                    int screenY = i - scrollOffset;
                    int xPos = lines[i].Text.IndexOf('_');
                    if (xPos < 0) xPos = lines[i].Text.Length;
                    return (xPos, screenY);
                }
            }
            return (0, 0);
        }

        private void Render(List<RenderLine> lines, int scrollOffset)
        {
            Console.Clear();
            for (int i = 0; i < Console.WindowHeight; i++)
            {
                int lineIdx = i + scrollOffset;
                if (lineIdx < lines.Count)
                {
                    var line = lines[lineIdx];
                    Console.ForegroundColor = line.Fg;
                    Console.BackgroundColor = line.Bg;
                    Console.SetCursorPosition(0, i);
                    Console.Write(line.Text.PadRight(Console.WindowWidth - 1));
                }
            }
            Console.ResetColor();
        }

        private IEnumerable<string> WrapText(string text, int maxWidth)
        {
            if (string.IsNullOrEmpty(text)) return new[] { string.Empty };
            var words = text.Split(' ');
            var lines = new List<string>();
            string currentLine = "";

            foreach (var word in words)
            {
                if (currentLine.Length + word.Length + 1 > maxWidth)
                {
                    lines.Add(currentLine.Trim());
                    currentLine = word + " ";
                }
                else
                {
                    currentLine += word + " ";
                }
            }

            if (currentLine.Length > 0)
                lines.Add(currentLine.Trim());

            return lines;
        }
    }
}
