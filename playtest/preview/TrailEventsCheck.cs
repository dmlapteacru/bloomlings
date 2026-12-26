using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The trail events as they are registered (<see cref="TrailEvents"/>), on every preview run: every text a page asks for is in the table under the
    /// event's own prefix and set (<c>TrailTextTests</c> checks the prefixes it lists, not the events'), and no two events share what must be an
    /// event's own: a launch both use pays the second one nothing, a file both use has each write over the other.
    /// </summary>
    public static class TrailEventsCheck
    {
        public static IEnumerable<string> Run(string root)
        {
            TrailEvent[] events = Fixtures.EventSeries(root).Select(pack => TrailEvents.Make(pack.Page)).OfType<TrailEvent>().ToArray();
            foreach (TrailEvent e in events)
            {
                foreach (string key in TrailText.Keys(e.TextPrefix, e.StatsSet, e.Plan).Where(key => !PlaytestText.Has(key)))
                {
                    yield return $"trail events: {e.TextPrefix} has no text {key}";
                }
            }

            foreach ((string what, Func<TrailEvent, string> own) in new (string, Func<TrailEvent, string>)[]
            {
                ("launch", e => e.Plan.EventId), ("file", e => e.FileName), ("texts' prefix", e => e.TextPrefix), ("statistics' set", e => e.StatsSet), ("Home bubble", e => e.BubbleKey), ("slots", e => e.Slots.Page),
            })
            {
                foreach (IGrouping<string, TrailEvent> same in events.GroupBy(own).Where(g => g.Count() > 1))
                {
                    yield return $"trail events: {same.Count()} events share the {what} {same.Key}";
                }
            }
        }
    }
}
