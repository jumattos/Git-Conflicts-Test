var tasks = new List<(string Title, bool Completed)>();

Console.WriteLine("Task list: add, list, complete, or quit");

while (true)
{
    Console.Write("> ");
    var command = Console.ReadLine();
    if (command is null)
    {
        break;
    }

    switch (command.Trim().ToLowerInvariant())
    {
        case "add":
            Console.Write("Task title: ");
            var title = Console.ReadLine();
            if (title is null)
            {
                return;
            }

            title = title.Trim();
            if (title.Length == 0)
            {
                Console.WriteLine("Task title cannot be empty.");
                break;
            }

            tasks.Add((title, false));
            Console.WriteLine("Task added.");
            break;

        case "list":
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks yet.");
            }

            for (var i = 0; i < tasks.Count; i++)
            {
                var (taskTitle, completed) = tasks[i];
                Console.WriteLine($"{i + 1}. [{(completed ? "x" : " ")}] {taskTitle}");
            }

            break;

        case "complete":
            Console.Write("Task number: ");
            var input = Console.ReadLine();
            if (input is null)
            {
                return;
            }

            if (!int.TryParse(input, out var number) || number < 1 || number > tasks.Count)
            {
                Console.WriteLine("Invalid task number.");
                break;
            }

            if (tasks[number - 1].Completed)
            {
                Console.WriteLine("Task was already complete.");
            }
            else
            {
                tasks[number - 1] = (tasks[number - 1].Title, true);
                Console.WriteLine("Marked as done.");
            }
            break;

        case "quit":
            return;

        default:
            Console.WriteLine("Unknown command. Use add, list, complete, or quit.");
            break;
    }
}
