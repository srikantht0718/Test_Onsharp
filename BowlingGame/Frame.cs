namespace BowlingGame;

/// <summary>
/// Represents a standard bowling frame (frames 1–9).
/// Each frame owns its rolls and knows whether it is complete,
/// a strike, or a spare — keeping scoring logic close to data.
/// </summary>
public class Frame
{
    protected readonly List<int> _rolls = new();

    /// <summary>How many pins were knocked down in this frame (excluding bonuses).</summary>
    public IReadOnlyList<int> Rolls => _rolls.AsReadOnly();

    public virtual bool IsComplete => IsStrike || _rolls.Count == 2;

    public bool IsStrike => _rolls.Count >= 1 && _rolls[0] == 10;

    public bool IsSpare => !IsStrike && _rolls.Count == 2 && _rolls[0] + _rolls[1] == 10;

    /// <summary>Total pins knocked down in this frame, without bonus look-ahead.</summary>
    public int PinsKnockedDown => _rolls.Sum();

    /// <summary>
    /// Records a roll for this frame after validating the pin count.
    /// </summary>
    public virtual void AddRoll(int pins)
    {
        if (IsComplete)
            throw new InvalidOperationException("Frame is already complete.");

        if (pins < 0 || pins > 10)
            throw new InvalidPinCountException(pins, "must be between 0 and 10.");

        // Second ball cannot exceed the remaining standing pins.
        if (_rolls.Count == 1 && _rolls[0] + pins > 10)
            throw new InvalidPinCountException(pins,
                $"only {10 - _rolls[0]} pin(s) remain standing this frame.");

        _rolls.Add(pins);
    }

    /// <summary>
    /// Display symbol for each roll (used by the scorecard renderer).
    /// </summary>
    public virtual string DisplaySymbol(int rollIndex)
    {
        if (rollIndex >= _rolls.Count) return " ";

        if (rollIndex == 0 && IsStrike)   return "X";
        if (rollIndex == 1 && IsSpare)    return "/";
        if (_rolls[rollIndex] == 0)       return "-";

        return _rolls[rollIndex].ToString();
    }
}

/// <summary>
/// The 10th frame has special rules:
/// • Strike on first ball  → 2 bonus rolls (3 total)
/// • Spare in first 2     → 1 bonus roll  (3 total)
/// • Open after 2 balls   → no bonus rolls (game over)
/// The 10th frame score is simply the sum of all balls rolled in it.
/// </summary>
public sealed class TenthFrame : Frame
{
    public override bool IsComplete =>
        (_rolls.Count == 3) ||                            // always done after 3
        (_rolls.Count == 2 && !IsStrike && !IsSpare);     // open frame — stop at 2

    private bool IsStrikeOnFirst => _rolls.Count >= 1 && _rolls[0] == 10;
    private bool IsSpareAfterTwo =>
        _rolls.Count >= 2 && !IsStrikeOnFirst && _rolls[0] + _rolls[1] == 10;

    public new bool IsStrike => IsStrikeOnFirst;
    public new bool IsSpare  => IsSpareAfterTwo;

    public override void AddRoll(int pins)
    {
        if (IsComplete)
            throw new GameCompleteException();

        if (pins < 0 || pins > 10)
            throw new InvalidPinCountException(pins, "must be between 0 and 10.");

        // Validate the second ball depending on the first.
        if (_rolls.Count == 1 && _rolls[0] != 10)
        {
            // First ball was not a strike — second cannot exceed remaining pins.
            if (_rolls[0] + pins > 10)
                throw new InvalidPinCountException(pins,
                    $"only {10 - _rolls[0]} pin(s) remain standing this frame.");
        }

        // Validate the third ball.
        if (_rolls.Count == 2)
        {
            if (IsStrikeOnFirst)
            {
                // After a strike on ball 1, ball 2 resets pins.
                // Ball 3 can be anything 0-10 regardless of ball 2
                // UNLESS ball 2 was also a strike — ball 3 still can be 0-10.
                // If ball 2 was NOT a strike, ball 3 can't exceed remaining pins.
                if (_rolls[1] != 10 && _rolls[1] + pins > 10)
                    throw new InvalidPinCountException(pins,
                        $"only {10 - _rolls[1]} pin(s) remain standing after the second ball.");
            }
            // If spare: third ball is a fresh rack, 0-10 is always valid.
        }

        _rolls.Add(pins);
    }

    public override string DisplaySymbol(int rollIndex)
    {
        if (rollIndex >= _rolls.Count) return " ";

        int pins = _rolls[rollIndex];

        // Ball 1
        if (rollIndex == 0)
            return pins == 10 ? "X" : pins == 0 ? "-" : pins.ToString();

        // Ball 2
        if (rollIndex == 1)
        {
            if (_rolls[0] == 10 && pins == 10) return "X";          // strike after strike
            if (_rolls[0] != 10 && _rolls[0] + pins == 10) return "/"; // spare
            return pins == 0 ? "-" : pins.ToString();
        }

        // Ball 3
        if (rollIndex == 2)
        {
            if (pins == 10) return "X";
            // If ball 2 wasn't a strike: could be picking up a spare.
            if (_rolls[1] != 10 && _rolls[1] + pins == 10) return "/";
            return pins == 0 ? "-" : pins.ToString();
        }

        return " ";
    }
}
