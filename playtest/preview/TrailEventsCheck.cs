using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Content.Rounds;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The trail events as they are registered (<see cref="TrailEvents"/>), on every preview run: every text a page asks for is in the table under the
    /// event's own prefix and set (<c>TrailTextTests</c> checks the prefixes it lists, not the events'), and no two events share what must be an
    /// event's own: a launch both use pays the second one nothing, a file both use has each write over the other. And the explainer with each stop
    /// next, on every phone: its captions on the screen, apart from each other and from every lit part. The bingo (<see cref="BingoEvent"/>) is held to the same.
    /// </summary>
    public static class TrailEventsCheck
    {
        public static IEnumerable<string> Run(string root, IReadOnlyList<(string Name, float Width, float Height, Insets Insets)> shapes)
        {
            EventPack[] packs = Fixtures.EventSeries(root).Where(pack => TrailEvents.Make(pack.Page) != null).ToArray();
            TrailEvent[] events = packs.Select(pack => TrailEvents.Make(pack.Page)!).ToArray();
            foreach (TrailEvent e in events)
            {
                foreach (string key in TrailText.Keys(e.TextPrefix, e.StatsSet, e.Plan).Where(key => !PlaytestText.Has(key)))
                {
                    yield return $"trail events: {e.TextPrefix} has no text {key}";
                }
            }

            foreach ((string what, Func<TrailEvent, string> own, string bingo) in new (string, Func<TrailEvent, string>, string)[]
            {
                ("launch", e => e.Plan.EventId, BingoEvent.Plan.EventId), ("file", e => e.FileName, BingoEvent.FileName), ("texts' prefix", e => e.TextPrefix, "summerbingo"),
                ("statistics' set", e => e.StatsSet, BingoEvent.StatsSet), ("Home bubble", e => e.BubbleKey, "event:summer-fest"), ("slots", e => e.Slots.Page, "ui.bingo"),
            })
            {
                foreach (IGrouping<string, string> same in events.Select(own).Append(bingo).GroupBy(name => name).Where(g => g.Count() > 1))
                {
                    yield return $"trail events: {same.Count()} events share the {what} {same.Key}";
                }
            }

            foreach ((string shape, float width, float height, Insets insets) in shapes)
            {
                using var p = new SkiaPainter((int)width, (int)height, insets, draw: false);
                foreach (EventPack pack in Fixtures.EventSeries(root).Where(pack => pack.Page == BingoEvent.Page))
                {
                    var s = new BingoSession(pack, null);
                    foreach (int won in new[] { 0, 9, 13, BingoPlan.Cells })
                    {
                        s.Set(Enumerable.Range(0, won), 0f);
                        foreach (string problem in Captions(p, BingoScreen.Guide(p, s)))
                        {
                            yield return $"events: the bingo's explainer with {won} pictures won on {shape}: {problem}";
                        }
                    }
                }

                foreach (EventPack pack in packs)
                {
                    var s = new TrailSession(TrailEvents.Make(pack.Page)!, pack, null);
                    TrailRegions r = TrailScreen.Regions(p, s.Event);
                    for (int stop = 0; stop < s.Plan.Stops; stop++)
                    {
                        s.Set(stop == 0 ? 0 : s.Cut.Bound(stop - 1), 0f);
                        s.View = TrailLook.Focus(r, stop);
                        foreach (string problem in Captions(p, TrailScreen.Guide(p, s)))
                        {
                            yield return $"trail events: {s.Event.TextPrefix}'s explainer with stop {stop + 1} next on {shape}: {problem}";
                        }
                    }
                }
            }
        }

        private static IEnumerable<string> Captions(IPainter p, Explainer guide)
        {
            Box[] blocks = guide.Items.Select(item => Explainers.Caption(p, item).Block).ToArray();
            for (int i = 0; i < blocks.Length; i++)
            {
                Box caption = blocks[i];
                if (caption.Top < 0f || caption.Bottom > p.Height - p.Insets.Bottom)
                {
                    yield return $"caption {i + 1} runs off the screen";
                }

                if (blocks.Skip(i + 1).Any(other => Fixtures.Overlap(caption, other)))
                {
                    yield return $"caption {i + 1} lies over another";
                }

                if (guide.Items.SelectMany(item => item.Spots).Any(spot => Fixtures.Overlap(caption, spot.Part)))
                {
                    yield return $"caption {i + 1} lies over a lit part";
                }

                if (guide.TapY > caption.Top && guide.TapY < caption.Bottom)
                {
                    yield return $"\"Tap to continue\" lies over caption {i + 1}";
                }
            }
        }
    }
}
