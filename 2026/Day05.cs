namespace AdventOfCode._2026;

using static Parser;

class Day05 : Solution
{
    delegate long ButtonFn(long text);
    
    private Parser<int> IntDigit => Digit.Select(d => d - '0');

    private Parser<ButtonFn> DigitButton => IntDigit.Select(static d => new ButtonFn(s => (s * 10) + d));

    private Parser<ButtonFn> MultiplyButton => ("*" + IntDigit).Select(static d => new ButtonFn(s => s * d));

    private Parser<ButtonFn> DivideButton => ("/" + IntDigit).Select(static d => new ButtonFn(s => s / d));

    private Parser<ButtonFn> ReplaceButton =>
        from a in Digit + "->"
        from b in Digit
        select new ButtonFn(s => long.Parse(s.ToString().Replace(a, b)));

    private Parser<ButtonFn> OctBtn => Str("oct").Select(_ => new ButtonFn(s => long.Parse(Convert.ToString(s, 8))));

    private Parser<ButtonFn> BkspBtn => Str("bksp").Select(_ => new ButtonFn(s => s / 10));

    private Parser<ButtonFn[]> Buttons => (
       "[" + (BkspBtn | OctBtn | ReplaceButton | DivideButton | MultiplyButton | DigitButton) + "]"
    ).List(' ');

    private long Solve(string input, int maxClicks)
    {
        var buttons = Buttons.MustParse(input);

        var open = new Queue<(long Value, int ClickCount)>();
        var seen = new HashSet<long>();
        open.Enqueue((0, 0));
        while (open.Count > 0)
        {
            var (txt, c) = open.Dequeue();
            
            int nextClicks = c + 1;
            foreach (var btn in buttons)
            {
                var nextText = btn(txt);
                if (nextText > 9999 || !seen.Add(nextText))
                    continue;

                if (nextClicks < maxClicks)
                    open.Enqueue((nextText, nextClicks));
            }
        }
        return seen.Sum();
    }

    protected override long? Part1()
    {
        Assert(Solve(Sample(), 3), 4268);
        return Solve(Input, 3);
    }

    protected override long? Part2()
    {  
        Assert(Solve(Sample(), int.MaxValue), 35332647);
        return Solve(Input, int.MaxValue);
    }
}
