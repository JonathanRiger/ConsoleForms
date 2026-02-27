using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleForms
{
    /// <summary>
    /// A view that displays a real-time updating table with a progress bar.
    /// </summary>
    public class DataCollectionTable
    {
        private readonly string[] _headers;
        private readonly List<string[]> _rows = new List<string[]>();
        private readonly object _lock = new object();
        
        private double _progress = 0.0;
        private int _scrollOffset = 0;
        private bool _autoScroll = true;
        private bool _renderRequested = false;

        /// <summary>
        /// Gets or sets a value indicating whether the progress bar is displayed above the table.
        /// </summary>
        public bool ShowProgressBar { get; set; } = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataCollectionTable"/> class with the specified headers.
        /// </summary>
        /// <param name="headers">The column headers for the table.</param>
        public DataCollectionTable(params string[] headers)
        {
            _headers = headers;
        }

        /// <summary>
        /// Adds a new row of data to the table.
        /// </summary>
        /// <param name="row">The array of string values representing the row cells.</param>
        public void AddRow(params string[] row)
        {
            lock (_lock)
            {
                _rows.Add(row);
                if (_autoScroll)
                {
                    int headerOffset = ShowProgressBar ? 4 : 3;
                    int maxScroll = Math.Max(0, _rows.Count - (Console.WindowHeight - headerOffset));
                    _scrollOffset = maxScroll;
                }
            }
            RequestRender();
        }

        /// <summary>
        /// Updates the overall progress displayed above the table.
        /// </summary>
        /// <param name="percentage">A value between 0.0 and 1.0 representing the completion percentage.</param>
        public void UpdateProgress(double percentage)
        {
            lock (_lock)
            {
                _progress = Math.Max(0, Math.Min(1.0, percentage));
            }
            RequestRender();
        }

        /// <summary>
        /// Shows the data collection table synchronously. Blocks until the <see cref="CancellationTokenSource"/> is cancelled.
        /// </summary>
        /// <param name="cts">The cancellation token source used to terminate the view.</param>
        public void Show(CancellationTokenSource cts)
        {
            RunTableLoop(cts);
        }

        /// <summary>
        /// Shows the data collection table asynchronously.
        /// </summary>
        /// <param name="cts">The cancellation token source used to terminate the view.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task ShowAsync(CancellationTokenSource cts)
        {
            return Task.Run(() => RunTableLoop(cts));
        }

        private void RequestRender()
        {
            _renderRequested = true;
        }

        private void RunTableLoop(CancellationTokenSource cts)
        {
            Console.CursorVisible = false;
            _renderRequested = true;

            while (!cts.IsCancellationRequested)
            {
                if (_renderRequested)
                {
                    _renderRequested = false;
                    Render();
                }

                if (Console.KeyAvailable)
                {
                    var keyInfo = Console.ReadKey(intercept: true);
                    lock (_lock)
                    {
                        int headerOffset = ShowProgressBar ? 4 : 3;
                        int linesPerPage = Console.WindowHeight - headerOffset;
                        int maxScroll = Math.Max(0, _rows.Count - linesPerPage);

                        switch (keyInfo.Key)
                        {
                            case ConsoleKey.UpArrow:
                                _scrollOffset = Math.Max(0, _scrollOffset - 1);
                                _autoScroll = (_scrollOffset == maxScroll);
                                break;
                            case ConsoleKey.DownArrow:
                                _scrollOffset = Math.Min(maxScroll, _scrollOffset + 1);
                                _autoScroll = (_scrollOffset == maxScroll);
                                break;
                            case ConsoleKey.PageUp:
                                _scrollOffset = Math.Max(0, _scrollOffset - linesPerPage);
                                _autoScroll = (_scrollOffset == maxScroll);
                                break;
                            case ConsoleKey.PageDown:
                                _scrollOffset = Math.Min(maxScroll, _scrollOffset + linesPerPage);
                                _autoScroll = (_scrollOffset == maxScroll);
                                break;
                            case ConsoleKey.Home:
                                _scrollOffset = 0;
                                _autoScroll = (_scrollOffset == maxScroll);
                                break;
                            case ConsoleKey.End:
                                _scrollOffset = maxScroll;
                                _autoScroll = true;
                                break;
                            case ConsoleKey.Escape:
                                cts.Cancel();
                                break;
                        }
                    }
                    RequestRender();
                }
                else
                {
                    Thread.Sleep(50);
                }
            }

            Console.CursorVisible = true;
        }

        private void Render()
        {
            lock (_lock)
            {
                Console.SetCursorPosition(0, 0);
                
                int width = Console.WindowWidth;

                // Draw Progress Bar
                if (ShowProgressBar)
                {
                    int progressWidth = width - 10; // Reserve space for "[] ", "100.0" and "%"
                    int filledWidth = (int)(_progress * progressWidth);
                    string bar = new string('=', filledWidth) + new string(' ', progressWidth - filledWidth);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"[{bar}] {(_progress * 100).ToString("0.0").PadLeft(5)}%\n");
                    Console.ResetColor();
                }

                // Draw Headers
                int colWidth = width / Math.Max(1, _headers.Length);
                Console.ForegroundColor = ConsoleColor.Black;
                Console.BackgroundColor = ConsoleColor.Gray;
                string headerLine = string.Join("", _headers.Select(h => h.PadRight(colWidth)));
                if (headerLine.Length > width) headerLine = headerLine.Substring(0, width);
                Console.Write(headerLine.PadRight(width) + "\n");
                Console.ResetColor();

                Console.WriteLine(new string('-', width));

                // Draw Virtual Rows
                int startY = ShowProgressBar ? 3 : 2;
                int maxVisibleRows = Console.WindowHeight - (ShowProgressBar ? 4 : 3);

                for (int i = 0; i < maxVisibleRows; i++)
                {
                    Console.SetCursorPosition(0, startY + i);
                    int rowIndex = _scrollOffset + i;

                    if (rowIndex < _rows.Count)
                    {
                        var row = _rows[rowIndex];
                        string rowLine = string.Join("", row.Select(c => (c ?? string.Empty).PadRight(colWidth)));
                        if (rowLine.Length > width) rowLine = rowLine.Substring(0, width);
                        Console.Write(rowLine.PadRight(width));
                    }
                    else
                    {
                        Console.Write(new string(' ', width)); // Clear empty rows
                    }
                }
            }
        }
    }
}
