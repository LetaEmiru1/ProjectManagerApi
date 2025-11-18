using System.ComponentModel;

var projectService = new ProjectService();

Console.WriteLine("Welcome to the Project Manager!");

while (true)
{
    Console.WriteLine("\n--- Main Menu ---");
    Console.WriteLine("1. Add a new Project");
    Console.WriteLine("2. Add a Task to a Project");
    Console.WriteLine("3. View a Project");
    Console.WriteLine("4. Mark a Task as Complete.");
    Console.WriteLine("5. Exit");
    Console.Write("Enter your choice: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddProject();
            break;
        case "2":
            AddTask();
            break;
        case "3":
            ViewProject();
            break;
        case "4":
            MarkTask();
            break;
        case "5":
            Console.WriteLine("Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid choice, please try again.");
            break;
    }
}


void AddProject()
{
    Console.Write("Enter the project name: ");
    var name = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(name))
    {
        var newProject = projectService.AddProject(name);
        Console.WriteLine($"Project '{newProject.Name}' created with ID: {newProject.Id}");
    }
    else
    {
        Console.WriteLine("Project name cannot be empty.");
    }
}

void AddTask()
{
    Console.Write("Enter the ID of the project to add a task to: ");
    if (int.TryParse(Console.ReadLine(), out int projectId))
    {
        Console.Write("Enter the task description: ");
        var description = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(description))
        {
            var newTask = projectService.AddTaskToProject(projectId, description);
            if (newTask != null)
            {
                Console.WriteLine($"Task '{newTask.Description}' added to project {projectId}. Task ID: {newTask.Id}");
            }
            else
            {
                Console.WriteLine($"Error: Project with ID {projectId} not found.");
            }
        }
        else
        {
            Console.WriteLine("Task description cannot be empty.");
        }
    }
    else
    {
        Console.WriteLine("Invalid project ID.");
    }
}

void ViewProject()
{
    Console.Write("Enter the project ID to view: ");
    if (int.TryParse(Console.ReadLine(), out int projectId))
    {
        var project = projectService.GetProjectById(projectId);
        if (project != null)
        {
            Console.WriteLine($"\n--- Project: {project.Name} (ID: {project.Id}) ---");
            if (project.Tasks.Any())
            {
                foreach (var task in project.Tasks)
                {
                    Console.WriteLine($"  - Task {task.Id}: {task.Description} [{(task.IsCompleted ? "Completed" : "Pending")}]");
                }
            }
            else
            {
                Console.WriteLine("  No tasks in this project yet.");
            }
        }
        else
        {
            Console.WriteLine($"Error: Project with ID {projectId} not found.");
        }
    }
    else
    {
        Console.WriteLine("Invalid project ID.");
    }
}

void MarkTask()
{
    Console.WriteLine("Enter project id: ");
    if(int.TryParse(Console.ReadLine(), out int projectId))
    {
        Console.WriteLine("Enter task id: ");
        if(int.TryParse(Console.ReadLine(), out int taskId))
        {
            bool success = projectService.MarkTaskAsComplete(projectId, taskId);
            if (success)
            {
                Console.WriteLine("Marked as complete");
            }
            else
            {
                Console.WriteLine("Project or Task error");
            }
        }
        else
        {
            Console.WriteLine("Invalid Task Id");
        }
    }
    else
    {
        Console.WriteLine("Invalid Project Id");
    }

}

