using System.CommandLine;

// 1. Define options and arguments
var nameOption = new Option<string>("--name", "-n")
{
    Description = "The name to greet",
    DefaultValueFactory = _ => "Test"
};

var countOption = new Option<int>("--count", "-c")
{
    Description = "Number of times to repeat",
    DefaultValueFactory = _ => 1
};

// 2. Define root command (and optional subcommands)
var rootCommand = new RootCommand("A clean C# CLI boilerplate")
{
    nameOption,
    countOption
};

// 3. Set execution handler
rootCommand.SetAction(parseResult =>
{
    Console.WriteLine($"{Renderer.renderBoard("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR")}");
});

// 4. Parse and invoke
return await rootCommand.Parse(args).InvokeAsync();