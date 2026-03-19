namespace BowlingGame;

/// <summary>
/// The core game engine — a state machine that accepts one roll at a time,
/// validates it in context, forwards it to the correct Frame, and computes
/// the running score including strike/spare look-ahead bonuses.
/// </summary>
public sealed class Game
{
    // ── State ─────────────────────────────────────────────────────────────────

    private readonly List<Frame> _frames = new();
    private int _currentFrameIndex = 0;

    public int CurrentFrameNumber => _currentFrameIndex + 1;

    public bool IsComplete => _frames.Count == 10 && _frames[9].IsComplete;

    // ── Rolling ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Accepts a single roll from the player.
    /// The game knows exactly which shot this is (first, second, bonus)
    /// and validates + routes it accordingly.
    /// </summary>
    public void Roll(int pins)
    {
        if (IsComplete)
            throw new GameCompleteException();

        EnsureCurrentFrame();
        _frames[_currentFrameIndex].AddRoll(pins);

        // Advance frame pointer once the current frame is complete.
        if (_frames[_currentFrameIndex].IsComplete && _currentFrameIndex < 9)
            _currentFrameIndex++;
    }

    // ── Scoring ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Calculates the total score using standard strike/spare look-ahead rules.
    /// Only bonus shots already recorded are included.
    /// </summary>
    public int Score()
    {
        // Flatten all rolls into a single sequence for bonus look-ahead.
        var allRolls = _frames.SelectMany(f => f.Rolls).ToList();
        int rollPointer = 0;
        int total = 0;

        for (int i = 0; i < _frames.Count; i++)
        {
            Frame frame = _frames[i];

            if (i == 9)
            {
                // 10th frame: just sum all balls, no external bonus.
                total += frame.PinsKnockedDown;
                break;
            }

            if (frame.IsStrike)
            {
                total += 10;
                // Add two bonus balls if they exist.
                if (rollPointer + 1 < allRolls.Count) total += allRolls[rollPointer + 1];
                if (rollPointer + 2 < allRolls.Count) total += allRolls[rollPointer + 2];
                rollPointer += 1; // strike only occupies 1 slot
            }
            else if (frame.IsSpare)
            {
                total += 10;
                // Add one bonus ball if it exists.
                if (rollPointer + 2 < allRolls.Count) total += allRolls[rollPointer + 2];
                rollPointer += 2;
            }
            else
            {
                total += frame.PinsKnockedDown;
                rollPointer += 2;
            }
        }

        return total;
    }

    // ── Display ───────────────────────────────────────────────────────────────

    /// <summary>Returns all frames for rendering a scorecard.</summary>
    public IReadOnlyList<Frame> Frames => _frames.AsReadOnly();

    // ── Helpers ───────────────────────────────────────────────────────────────

    private void EnsureCurrentFrame()
    {
        while (_frames.Count <= _currentFrameIndex)
        {
            _frames.Add(_currentFrameIndex == 9 ? new TenthFrame() : new Frame());
        }
    }

    /// <summary>
    /// Describes what ball the player is about to throw — used for prompting.
    /// </summary>
    public string NextRollDescription()
    {
        if (IsComplete) return "Game complete";

        EnsureCurrentFrame();
        Frame f = _frames[_currentFrameIndex];
        int frameNum = _currentFrameIndex + 1;

        if (_currentFrameIndex == 9)
        {
            return f.Rolls.Count switch
            {
                0 => $"Frame {frameNum} — Ball 1",
                1 => "Frame 10 — Ball 2",
                2 => "Frame 10 — Bonus Ball 3",
                _ => "Game complete"
            };
        }

        return f.Rolls.Count == 0
            ? $"Frame {frameNum} — Ball 1"
            : $"Frame {frameNum} — Ball 2";
    }
}
