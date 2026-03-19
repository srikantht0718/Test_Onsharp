using BowlingGame;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("""
  ____                    _ _             
 |  _ \                  | (_)            
 | |_) | _____      _____| |_ _ __   __ _ 
 |  _ < / _ \ \ /\ / / __| | | '_ \ / _` |
 | |_) | (_) \ V  V /\__ \ | | | | | (_| |
 |____/ \___/ \_/\_/ |___/_|_|_| |_|\__, |
                                      __/ |
                                     |___/ 
""");
Console.ResetColor();
Console.WriteLine("  Enter the number of pins knocked down for each ball.");
Console.WriteLine("  The game will guide you through every shot.\n");

var game = new Game();

while (!game.IsComplete)
{
    // Show scorecard after every roll (after the first frame has started).
    if (game.Frames.Any())
        Scorecard.Render(game);

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write($"  {game.NextRollDescription()} — Pins knocked down: ");
    Console.ResetColor();

    string? input = Console.ReadLine()?.Trim();

    if (!int.TryParse(input, out int pins))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ✗  Please enter a whole number.");
        Console.ResetColor();
        continue;
    }

    try
    {
        game.Roll(pins);
    }
    catch (InvalidPinCountException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ✗  {ex.Message}");
        Console.ResetColor();
    }
    catch (GameCompleteException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ✗  {ex.Message}");
        Console.ResetColor();
        break;
    }
}

// Final scorecard
Scorecard.Render(game);
