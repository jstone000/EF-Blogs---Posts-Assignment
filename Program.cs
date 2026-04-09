using NLog;
using Microsoft.EntityFrameworkCore;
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
       CreatePost(logger);      // Option 3: Create a new post 
      break;

    case "4":
       DisplayAllPosts(logger); // Option 4: Display all posts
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

// Method to create a post
static void CreatePost(Logger logger)
{
  try
  {
   // First, let user choose what blog they want to add the post to
    var selectedBlog = SelectBlog(logger);
    
    if (selectedBlog == null)
    {
      return; // If no blog is selected, exit the method
    }

    // Get post details from user
    Console.Write("Enter post title: ");
    string title = Console.ReadLine();

    Console.Write("Enter post content: ");
    string content = Console.ReadLine();

    // Create new post object with user input and selected blog
    var post = new Post
    {
      Title = title,
      Content = content,
      BlogId = selectedBlog.BlogId  // Link post to the selected blog using its ID
    };

    // Save the new post to the database
    using var context = new DataContext();
    context.Posts.Add(post);
    context.SaveChanges();

    // Inform user of success and log the creation
    Console.WriteLine("Post created successfully");
    logger.Info($"Created post: {title} in blog: {selectedBlog.Name}"); // Log successful creation
  }
  catch (Exception ex)
  {
    logger.Error(ex, "Error creating post");        // Log any errors
  }
}

// Method to display all posts
static void DisplayAllPosts(Logger logger)
{
  try 
  {
    // Let user select which blog's posts they want to see
    var blog = SelectBlog(logger);

    // If no blog is selected, exit the method
    if (blog == null)
    {
      Console.WriteLine("No blog selected. Returning to main menu.");
      return;
    }

    // Connect to database and retrieve posts for the selected blog
    using var context = new DataContext();

    // Load all posts for the selected blog
        var posts = context.Posts
                           .Where(p => p.BlogId == blog.BlogId)
                           .Include(p => p.Blog)   // Load blog info for display
                           .ToList();


  Console.WriteLine($"\nPosts for Blog: {blog.Name}");
  Console.WriteLine($"Total Posts: {posts.Count}\n");

  // Loop through each post and print details
  foreach (var post in posts)
  {
   Console.WriteLine($"Title: {post.Title}");
            Console.WriteLine($"Content: {post.Content}");
            Console.WriteLine($"Blog: {post.Blog?.Name}");
            Console.WriteLine("-----------------------------");

  }

  // Log successful display of posts
 logger.Info($"Displayed posts for blog '{blog.Name}'");
  }
  catch (Exception ex)
  {
    logger.Error(ex, "Error displaying posts");      // Log any errors
  }
}

// Helper method for Blog selection
static Blog? SelectBlog(Logger logger)
{
  try
  {
    // Create a datatbase connection
    using var context = new DataContext();
    var blogs = context.Blogs.ToList();      // Get all blogs

    // If there are no blogs, return null
    if (blogs.Count == 0)
    {
      Console.WriteLine("No blogs available. Please add a blog first.");
      return null;
    }

    // Display all blogs so user can choose one
    Console.WriteLine("Select a blog:");
    foreach (var blog in blogs)
    {
      Console.WriteLine($"{blog.BlogId}) {blog.Name}");
    }

    // Get user to select a blog by ID
    Console.Write("Enter blog ID: ");
    string input = Console.ReadLine();

    // Using TryParse so program doesn't crash if user enters invalid input
    if (!int.TryParse(input, out int blogId))
    {
      Console.WriteLine("Invalid input. Please enter a valid blog ID.");
      return null;
    }

    // Look up the blog by id
    var selectedBlog = context.Blogs.FirstOrDefault(b => b.BlogId == blogId);

    // If no blog is found with that ID, inform the user and return null
    if (selectedBlog == null)
    {
      Console.WriteLine("No blog found with that ID. Please try again.");
      return null;
    }

    return selectedBlog; // Return the selected blog

  } catch (Exception ex)
  {
    logger.Error(ex, "Error selecting blog");
    return null;
  }
}