using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

Boolean running = true;
while (running)
{
  // Display menu
Console.WriteLine("Enter your selection:");
Console.WriteLine("1) Display All Blogs");
Console.WriteLine("2) Add a Blog");
Console.WriteLine("3) Create a Post");
Console.WriteLine("4) Display All Posts");
Console.WriteLine("Enter q to quit");

Console.Write("Selection: ");
string input = Console.ReadLine();

switch (input.ToLower())
  {
    case "1":
      DisplayAllBlogs(logger);
      break;
    case "2":
      AddBlog(logger);
      break;
    case "3":
      // CreatePost(logger);
      break;  
    case "4":
      // DisplayAllPosts(logger);
      break;
    case "q":
      running = false;
      break;
    default:
      Console.WriteLine("Invalid selection");
      break;
  }
}
logger.Info("Program ended");

// Method to display all blogs
static void DisplayAllBlogs(Logger logger)
{
  try
  {
    using var context = new DataContext();
    var blogs = context.Blogs.ToList();

    Console.WriteLine("All blogs in database:");
    foreach (var blog in blogs)
    {
      Console.WriteLine($"Blog ID: {blog.BlogId}, Name: {blog.Name}");
    }
    logger.Info("Displayed all blogs");
  }
  catch (Exception ex)
  {
    logger.Error(ex, "Error displaying blogs");
  }
}