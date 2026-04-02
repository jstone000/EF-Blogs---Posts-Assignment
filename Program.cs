using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");


// Create and save a new Blog
Console.Write("Enter a name for a new Blog: ");
var name = Console.ReadLine();

var blog = new Blog { Name = name };

var db = new DataContext();
db.AddBlog(blog);
logger.Info("Blog added - {name}", name);

// Display all Blogs from the database
var query = db.Blogs.OrderBy(b => b.Name);

Console.WriteLine("All blogs in the database:");
foreach (var item in query)
{
  Console.WriteLine(item.Name);
}

logger.Info("Program ended");

// Temporary Menu for assignment.
Console.WriteLine("Enter your selection:");
Console.WriteLine("1. Display All Blogs");
Console.WriteLine("2. Add a Blog");
Console.WriteLine("3. Create a Post");
Console.WriteLine("4. Display A Posts");
Console.WriteLine("Enter q to quit");