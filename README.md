# ConsoleForms

`ConsoleForms` is a versatile and interactive C# class library designed to easily build rich UI components directly within the terminal/console. It simplifies the process of creating asynchronous console-based user interactions such as menus, structured forms with validation, prompt dialogs, real-time data collection tables, and formatted exception viewers.

## Features

- **Selection Menu**: Navigate and select from a list of options using arrow keys and Enter.
- **Prompt View**: Overlay a simple question/dialog box with customizable buttons over existing console content.
- **Form View**: A robust, dynamically generated vertical form with built-in or custom validation, secret fields (passwords), and options selection.
- **Data Collection Table**: Real-time updating table view for displaying logs or streaming metric data.
- **Exception View**: Specialized formatted UI to display `Exception` details visibly for the user during crashes or error states.
- **Async/Sync Support**: All views support both synchronous (`Show()`) and asynchronous (`ShowAsync()`) APIs.

## Getting Started

### Example 1: Creating a Selection Menu
```csharp
var options = new[] { "Apples", "Bananas", "Cherries", "Dates", "Elderberries" };
var menu = new SelectionMenu(options, "Select your favorite fruit:");
string choice = await menu.ShowAsync();
```

### Example 2: Simple Prompt
```csharp
var prompt = new Prompt("Do you want to continue?", new[] { "Yes", "No", "Cancel" });
string result = await prompt.ShowAsync();
```

### Example 3: Rich Form with Validation
```csharp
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
    new FormField("Password", "A secret password")
    {
        IsSecret = true,
        Validator = s => (s.Length >= 8 ? ValidationResult.Success : ValidationResult.Failed("Password must be at least 8 characters"))
    }
};

var form = new Form(fields, "User Registration Form");
var result = await form.ShowAsync();

if (result.IsSuccess)
{
    Console.WriteLine($"Name: {result.Values["FirstName"]}");
}
```

### Example 4: Real-time Data Table
```csharp
var table = new DataCollectionTable("ID", "Timestamp", "Value", "Status");
var cts = new CancellationTokenSource();

// Add rows dynamically while the UI blocks awaiting user cancellation
var _ = Task.Run(async () => {
    while (!cts.IsCancellationRequested)
    {
        table.AddRow("1", DateTime.Now.ToString("T"), "100.5", "OK");
        table.UpdateProgress(0.5); // Update progress bar
        await Task.Delay(500, cts.Token);
    }
});

await table.ShowAsync(cts); // Press ESC to stop
```

## Demo Application

To see these views in action, refer to the included `ConsoleForms.Demo` project. Simply set it as your startup project and run the demo to explore the interactive components interactively!

## License
MIT
