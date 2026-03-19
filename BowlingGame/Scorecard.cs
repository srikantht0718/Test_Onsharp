namespace BowlingGame;

/// <summary>
/// Renders a classic ASCII bowling scorecard to the console.
///
/// Example output:
/// ┌───────────────────────────────────────────────────────────────────────────────────────┐
/// │                         B O W L I N G   S C O R E C A R D                           │
/// ├────────┬────────┬────────┬────────┬────────┬────────┬────────┬────────┬────────┬──────────┤
/// │   1    │   2    │   3    │   4    │   5    │   6    │   7    │   8    │   9    │    10    │
/// ├────────┼────────┼────────┼────────┼────────┼────────┼────────┼────────┼────────┼──────────┤
/// │  X     │  X     │  X     │  X     │  X     │  X     │  X     │  X     │  X     │ X  X  X │
/// ├────────┼────────┼────────┼────────┼────────┼────────┼────────┼────────┼────────┼──────────┤
/// │  300   │  270   │  ...
/// </summary>
public static class Scorecard
{
    // Column widths
    private const int NormalWidth  = 8;
    private const int TenthWidth   = 10;

    public static void Render(Game game)
    {
        var frames = game.Frames;
        int frameCount = frames.Count;

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔" + new string('═', 91) + "╗");
        Console.WriteLine("║" + "  B O W L I N G   S C O R E C A R D".PadLeft(56).PadRight(91) + "║");
        Console.WriteLine("╠" + new string('═', 91) + "╣");
        Console.ResetColor();

        // Frame header row
        string frameHeader = BuildRow(i => i == 9
            ? CenterPad("10", TenthWidth)
            : CenterPad((i + 1).ToString(), NormalWidth));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("║" + frameHeader + "║");
        Console.ResetColor();
        Console.WriteLine("╠" + BuildSeparator() + "╣");

        // Roll symbols row
        string rollRow = BuildRow(i =>
        {
            if (i >= frameCount) return i == 9
                ? new string(' ', TenthWidth)
                : new string(' ', NormalWidth);

            Frame f = frames[i];
            string width = i == 9 ? "" : "";

            if (i == 9)
            {
                string b1 = f.DisplaySymbol(0);
                string b2 = f.DisplaySymbol(1);
                string b3 = f.DisplaySymbol(2);
                return CenterPad($"{b1}  {b2}  {b3}", TenthWidth);
            }
            else
            {
                if (f.IsStrike) return CenterPad("X", NormalWidth);
                return CenterPad($"{f.DisplaySymbol(0)}  {f.DisplaySymbol(1)}", NormalWidth);
            }
        });
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("║" + rollRow + "║");
        Console.ResetColor();
        Console.WriteLine("╠" + BuildSeparator() + "╣");

        // Running score row — compute progressive totals
        int[] runningScores = ComputeRunningScores(frames);
        string scoreRow = BuildRow(i =>
        {
            if (i >= frameCount || runningScores[i] < 0)
                return i == 9
                    ? new string(' ', TenthWidth)
                    : new string(' ', NormalWidth);

            string score = runningScores[i].ToString();
            return i == 9
                ? CenterPad(score, TenthWidth)
                : CenterPad(score, NormalWidth);
        });
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("║" + scoreRow + "║");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╚" + new string('═', 91) + "╝");
        Console.ResetColor();

        // Show total score prominently
        if (game.IsComplete)
        {
            int total = game.Score();
            Console.ForegroundColor = total == 300 ? ConsoleColor.Yellow : ConsoleColor.White;
            Console.WriteLine();
            string tag = total == 300 ? " ★ PERFECT GAME! ★" : "";
            Console.WriteLine($"  FINAL SCORE: {total}{tag}");
            Console.ResetColor();
        }

        Console.WriteLine();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static string BuildRow(Func<int, string> cellContent)
    {
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < 10; i++)
        {
            sb.Append(cellContent(i));
            if (i < 9) sb.Append('│');
        }
        return sb.ToString();
    }

    private static string BuildSeparator()
    {
        var parts = Enumerable.Range(0, 9)
            .Select(_ => new string('─', NormalWidth))
            .Append(new string('─', TenthWidth));
        return string.Join('┼', parts);
    }

    private static string CenterPad(string text, int width)
    {
        if (text.Length >= width) return text;
        int total = width - text.Length;
        int left  = total / 2;
        int right = total - left;
        return new string(' ', left) + text + new string(' ', right);
    }

    /// <summary>
    /// Builds cumulative running totals for each completed frame.
    /// Returns -1 for frames where the bonus hasn't been rolled yet.
    /// </summary>
    private static int[] ComputeRunningScores(IReadOnlyList<Frame> frames)
    {
        int[] result = Enumerable.Repeat(-1, 10).ToArray();
        var allRolls = frames.SelectMany(f => f.Rolls).ToList();
        int rollPointer = 0;
        int running = 0;

        for (int i = 0; i < frames.Count; i++)
        {
            Frame frame = frames[i];

            if (i == 9)
            {
                if (frame.IsComplete)
                {
                    running += frame.PinsKnockedDown;
                    result[i] = running;
                }
                break;
            }

            if (frame.IsStrike)
            {
                if (rollPointer + 2 >= allRolls.Count) break; // bonus not yet rolled
                running += 10 + allRolls[rollPointer + 1] + allRolls[rollPointer + 2];
                result[i] = running;
                rollPointer += 1;
            }
            else if (frame.IsSpare)
            {
                if (rollPointer + 2 >= allRolls.Count) break; // bonus not yet rolled
                running += 10 + allRolls[rollPointer + 2];
                result[i] = running;
                rollPointer += 2;
            }
            else if (frame.IsComplete)
            {
                running += frame.PinsKnockedDown;
                result[i] = running;
                rollPointer += 2;
            }
            else break;
        }

        return result;
    }
}
