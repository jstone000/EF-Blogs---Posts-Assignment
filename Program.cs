using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

// Main program loop keeps running until user chooses to quit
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

  // Handle user input and call the correct method
  switch (input.ToLower())
  {
    case "1":
      DisplayAllBlogs(logger);   // Option 1: Show all blogs
      break;

    case "2":
      AddBlog(logger);           // Option 2: Add a new blog
      break;

    case "3":
      // CreatePost(logger);     // Placeholder for future feature
      break;

    case "4":
      // DisplayAllPosts(logger); // Placeholder for future feature
      break;

    case "q":
      running = false;           // Ends the loop and exits the program
      break;

    default:
      Console.WriteLine("Invalid selection"); // Handles bad input
      break;
  }
}

logger.Info("Program ended");


// Method to display all blogs
static void DisplayAllBlogs(Logger logger)
{
  try
  {
    using var context = new DataContext();   // Creates database connection
    var blogs = context.Blogs.ToList();      // Retrieves all blogs

    Console.WriteLine("All blogs in database:");

    // Loop through each blog and print details
    foreach (var blog in blogs)
    {
      Console.WriteLine($"Blog ID: {blog.BlogId}, Name: {blog.Name}");
    }

    logger.Info("Displayed all blogs");      // Log successful operation
  }
  catch (Exception ex)
  {
    logger.Error(ex, "Error displaying blogs"); // Log any errors
  }
}


// Method to add a blog
static void AddBlog(Logger logger)
{
  try
  {
    Console.Write("Enter blog name: ");       // Ask user for blog name
    string name = Console.ReadLine();

    var blog = new Blog { Name = name };      // Create new blog object

    using var context = new DataContext();    // Connect to database
    context.AddBlog(blog);                    // Save blog to database

    Console.WriteLine("Blog added successfully");
    logger.Info($"Added blog: {name}");       // Log successful addition
  }
  catch (Exception ex)
  {
    logger.Error(ex, "Error adding blog");    // Log any errors
  }
}