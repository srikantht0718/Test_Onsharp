namespace BowlingGame;

/// <summary>
/// Thrown when a roll is attempted on a completed game.
/// </summary>
public sealed class GameCompleteException : InvalidOperationException
{
    public GameCompleteException()
        : base("The game is already complete. No more rolls are allowed.") { }
}

/// <summary>
/// Thrown when an invalid number of pins is provided for a roll.
/// </summary>
public sealed class InvalidPinCountException : ArgumentOutOfRangeException
{
    public InvalidPinCountException(int pins, string reason)
        : base(nameof(pins), pins, $"Invalid pin count ({pins}): {reason}") { }
}
