using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsoleForms;

namespace ConsoleForms.Demo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Clear();
            bool exit = false;

            while (!exit)
            {
                var menuOptions = new[] 
                { 
                    "1. Show Selection Menu",
                    "2. Show Prompt View",
                    "3. Show Form View",
                    "4. Show Data Collection Table",
                    "5. Show Exception View",
                    "6. Exit"
                };

                var menu = new SelectionMenu(menuOptions, "ConsoleForms Demo Application");
                string selection = await menu.ShowAsync();

                switch (selection)
                {
                    case "1. Show Selection Menu":
                        await TestSelectionMenu();
                        break;
                    case "2. Show Prompt View":
                        await TestPrompt();
                        break;
                    case "3. Show Form View":
                        await TestForm();
                        break;
                    case "4. Show Data Collection Table":
                        await TestDataCollection();
                        break;
                    case "5. Show Exception View":
                        await TestExceptionView();
                        break;
                    case "6. Exit":
                        exit = true;
                        break;
                }
            }

            Console.Clear();
            Console.WriteLine("Goodbye!");
        }

        static async Task TestSelectionMenu()
        {
            var options = new[] { "Apples", "Bananas", "Cherries", "Dates", "Elderberries" };
            var menu = new SelectionMenu(options, "Select your favorite fruit:");
            string choice = menu.Show();
            
            var prompt = new Prompt($"You selected {choice}. Is this correct?", new[] { "Yes", "No" });
            prompt.Show();
        }

        static async Task TestPrompt()
        {
            Console.Clear();
            Console.WriteLine("This is some background text.");
            Console.WriteLine("The prompt should appear over this text,");
            Console.WriteLine("and when it closes, this text should be perfectly visible again.");
            Console.WriteLine(new string('.', 50));
            Console.WriteLine("Press any key to show the prompt...");
            Console.ReadKey(true);

            var prompt = new Prompt("Do you want to continue?", new[] { "Yes", "No", "Cancel" });
            string result = await prompt.ShowAsync();

            Console.SetCursorPosition(0, 6);
            Console.WriteLine($"Prompt returned: {result}                                      ");
            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey(true);
        }

        static async Task TestForm()
        {
            var fields = new List<FormField>
            {
                new FormField("FirstName", "Your given name")
                {
                    Validator = s => (!string.IsNullOrWhiteSpace(s) ? ValidationResult.Success : ValidationResult.Failed("First name cannot be empty"))
                },
                new FormField("Age", "Your age in years")
                {
                    Validator = s => (int.TryParse(s, out int a) && a >= 0 ? ValidationResult.Success : ValidationResult.Failed("Age must be a positive integer"))
                },
                new FormField("Role", "Select your role")
                {
                    Options = new List<string> { "User", "Admin", "Guest", "Moderator" }
                },
                new FormField("Password", "A secret password")
                {
                    IsSecret = true,
                    Validator = s => (s.Length >= 8 ? ValidationResult.Success : ValidationResult.Failed("Password must be at least 8 characters"))
                }
            };

            var form = new Form(fields, "User Registration Form");
            var result = form.Show();

            Console.Clear();
            if (result.IsSuccess)
            {
                Console.WriteLine("Form submitted successfully!");
                foreach (var kvp in result.Values!)
                {
                    Console.WriteLine($"{kvp.Key}: {(kvp.Key == "Password" ? "********" : kvp.Value)}");
                }
            }
            else
            {
                Console.WriteLine("Form was cancelled.");
            }

            Console.WriteLine("\nPress any key to return to main menu...");
            Console.ReadKey(true);
        }

        static async Task TestDataCollection()
        {
            var table = new DataCollectionTable("ID", "Timestamp", "Value 1", "Value 2", "Status");
            var cts = new CancellationTokenSource();

            var updateTask = Task.Run(async () =>
            {
                int id = 1;
                var rnd = new Random();
                
                while (!cts.IsCancellationRequested)
                {
                    table.AddRow(
                        id.ToString(), 
                        DateTime.Now.ToString("HH:mm:ss.fff"),
                        rnd.Next(100, 999).ToString(),
                        rnd.NextDouble().ToString("0.000"),
                        id % 5 == 0 ? "WARNING" : "OK"
                    );

                    table.UpdateProgress(Math.Min(1.0, id / 100.0));

                    id++;
                    await Task.Delay(200, cts.Token).ConfigureAwait(false);
                }
            });

            // Run the table display synchronously (or await it)
            // It will block until ESC is pressed and CTS is cancelled
            await table.ShowAsync(cts);

            try { await updateTask; } catch (TaskCanceledException) { }

            Console.Clear();
            Console.WriteLine("Data collection ended.");
            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey(true);
        }

        static async Task TestExceptionView()
        {
            Console.Clear();
            Console.WriteLine("Simulating a crash in 3... 2... 1...");
            Thread.Sleep(1000);

            try
            {
                throw new InvalidOperationException("The main warp drive has overloaded.", new Exception("Inner exception: Coolant leak detected."));
            }
            catch (Exception ex)
            {
                var exView = new ExceptionView(ex);
                exView.Show(); // Or await exView.ShowAsync();
            }

            Console.SetCursorPosition(0, 2);
            Console.WriteLine("Crash mitigated. System restored.                ");
            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey(true);
        }
    }
}
