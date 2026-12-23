using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Preview
{
    /// <summary>
    /// The time Twig's Slingshot+ takes to draw its biggest table (<c>--slingshot-time [frames]</c>; the skins plan's P2
    /// measure): the table with the stage that has the most pieces, at rest, on a 1080 × 2340 page; per frame the kit's
    /// renderer (turn, cull, order and paint the solids into its draw list), the painter's recording of that list, and the
    /// raster of the recording into pixels, at rest (solids drawn as the frame before are copied) and with every item tumbling,
    /// each about an axis of its own at 0.04 to 0.12 radians a frame while it drifts (a whole table coming down at once: more
    /// than any shot does). It prints the medians, the means and the 95th of a hundred frames in milliseconds, the list's meshes, vertices, indices and paths, and an estimate of the
    /// APK painter's JNI calls.
    /// </summary>
    public static class SlingshotPhysicsTiming
    {
        /// <summary>The tables timed: the game's, or the building set's drafts (<c>draft</c> after the switch).</summary>
        public static IReadOnlyList<PhysicsStage> Stages { get; set; } = PhysicsItems.Stages;

        /// <summary>Whether the trial pack of the old kinds is timed too (<c>packs</c> after the switch).</summary>
        public static bool Packs { get; set; }

        public static int Run(int frames)
        {
            int biggest = 0;
            for (int s = 1; s < Stages.Count; s++)
            {
                if (Stages[s].Pieces.Count > Stages[biggest].Pieces.Count)
                {
                    biggest = s;
                }
            }

            if (frames == 0)
            {
                // The pictures alone: what each takes to paint and what they hold.
                Memory();
                return 0;
            }

            FirstFrames();
            List<VolumeItem> items = Table(biggest);
            string seen = PhysicsView.CameraDegrees > 0f ? $", a camera of {PhysicsView.CameraDegrees:0} degrees" : string.Empty;
            Time("stage " + (biggest + 1) + seen, items, SlingshotPhysicsVolumeArt.Look, frames, biggest);
            Time("stage " + (biggest + 1) + seen + ", a dozen of them on the ground", Fallen(items, 12), SlingshotPhysicsVolumeArt.Look, frames, biggest);
            Breaks("stage " + (biggest + 1) + seen, items, frames, biggest);
            if (Packs)
            {
                List<VolumeItem> packed = Packed();
                Time("packed, as the page draws the kinds", packed, SlingshotPhysicsVolumeArt.Look, frames);
                Time("packed, the sample forms", packed, new SlingshotFormsDemo(), frames);
            }

            Memory();
            return 0;
        }

        /// <summary>The same things with the first <paramref name="count"/> of them on the ground before and behind the table, as after a collapse.</summary>
        private static List<VolumeItem> Fallen(List<VolumeItem> items, int count) => items.Select((item, i) => i >= count ? item
            : new VolumeItem(item.Kind, 0.5f + (i % 6 * 0.85f), PhysicsView.FloorY + 0.34f, i < 6 ? -1.8f : 1.9f, PhysicsRotation.About(0.3f, 1f, 0.2f * i, 0.5f * i), item.Span, item.Damage, item.Struck, design: item.Design, id: item.Id)).ToList();

        /// <summary>A table's things as its game sets them, in the looks they wear.</summary>
        private static List<VolumeItem> Table(int stage)
        {
            using var game = new SlingshotPhysicsGame(Stages, stage);
            game.Advance(0.5f);
            return game.Items.Select(item => new VolumeItem(item.Kind, item.X, item.Y, item.Z, item.Rotation, item.Span, design: SlingshotPhysicsBreaks.Design(item.Placed, item.Id, game.Stages[stage].Placements), id: item.Id)).ToList();
        }

        /// <summary>Each table's first frame with nothing made ahead but the forms (the page prepares them on a worker, the first table's first), and what those forms take to build.</summary>
        private static void FirstFrames()
        {
            for (int s = 0; s < Stages.Count; s++)
            {
                List<VolumeItem> items = Table(s);
                long t0 = Stopwatch.GetTimestamp();
                foreach (VolumeItem item in items)
                {
                    VolumeForms.Of(SlingshotPhysicsVolumeArt.Look, item);
                }

                long t1 = Stopwatch.GetTimestamp();
                var renderer = SlingshotPhysicsVolumeArt.NewRenderer();
                renderer.Begin();
                items.ForEach(item => renderer.Add(item));
                VolumeDrawList list = renderer.Build();
                long t2 = Stopwatch.GetTimestamp();
                Console.WriteLine($"slingshot+ table {s + 1}: {items.Count} things, its forms built in {Ms(t1 - t0):0} ms (ahead, on the worker), then its first frame's drawing {Ms(t2 - t1):0.0} ms; {Calls(list, out string roles)} calls ({roles})");
            }
        }

        /// <summary>
        /// The dearest moment of a shot: six things break in one frame while everything else tumbles. The frame that cuts them, then
        /// the frames their pieces show.
        /// </summary>
        private static void Breaks(string name, List<VolumeItem> items, int frames, int stage)
        {
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            VolumeViewport view = SlingshotPhysicsLook.View(SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f)));
            // What each kind's cut costs on one core, once warm.
            var alone = new VolumeShards(SlingshotPhysicsVolumeArt.Look);
            Console.WriteLine("slingshot+ a cut on one core: " + string.Join(", ", Enum.GetValues<PhysicsItemKind>().Where(k => PhysicsItems.Of(k).Hits is 1 or 2).Select(k =>
            {
                int damage = PhysicsItems.Of(k).Hits - 1;
                var item = new VolumeItem(k, 3f, 1f, 0f, PhysicsRotation.About(0.2f, 1f, 0.1f, 0.4f), 0f, damage, damage, design: k == PhysicsItemKind.Jar ? 3 : 2, id: 7);
                var times = new List<double>();
                for (int i = 0; i < 60; i++)
                {
                    long t0 = Stopwatch.GetTimestamp();
                    alone.Cut(item, i);
                    times.Add(Ms(Stopwatch.GetTimestamp() - t0));
                }

                return $"{k} {Median(times.Skip(20).ToList()):0.0}";
            })) + " ms");

            List<VolumeItem> broken = items.Where(i => PhysicsItems.Of(i.Kind).Hits > 0 && SlingshotFormsBreaks(i)).OrderBy(i => i.Id * 7 % items.Count).Take(6).ToList();
            List<VolumeItem> rest = items.Where(i => !broken.Any(b => b.Id == i.Id)).ToList();
            var renderer = SlingshotPhysicsVolumeArt.NewRenderer();
            var shards = broken.Select(_ => new VolumeShards(SlingshotPhysicsVolumeArt.Look)).ToList();
            var cuts = new List<double>();
            var cutting = new List<double>();
            var frame = new List<double>();
            int most = 0;
            for (int f = 0; f < Math.Max(240, frames); f++)
            {
                float since = f % 40 / 24f;
                p.BeginFrame();
                long t0 = Stopwatch.GetTimestamp();
                if (f % 40 == 0)
                {
                    System.Threading.Tasks.Parallel.For(0, broken.Count, b => shards[b].Cut(broken[b].With(PhysicsItems.Of(broken[b].Kind).Hits - 1, 0, 0f), broken[b].Id));
                    cutting.Add(Ms(Stopwatch.GetTimestamp() - t0));
                }

                renderer.Begin();
                SlingshotPhysicsScreen.AddTables(renderer, Stages[stage].Boards, stage);
                for (int i = 0; i < rest.Count; i++)
                {
                    VolumeItem item = rest[i];
                    renderer.Add(new VolumeItem(item.Kind, item.X, item.Y, item.Z, PhysicsRotation.About(i % 3 - 1f, 0.4f, i % 5 - 2f, f * 0.05f).After(item.Rotation), item.Span, design: item.Design, id: item.Id, moving: true));
                }

                for (int b = 0; b < broken.Count; b++)
                {
                    renderer.AddAnchor(broken[b], 64 + b);
                }

                VolumeDrawList list = renderer.Build();
                int calls = Jni(list);
                SlingshotPhysicsVolumeArt.Paint(p, list, view, tag =>
                {
                    VolumeDrawList pieces = shards[tag - 64].At(since, 0f, 0f, 0.4f);
                    calls += Jni(pieces);
                    SlingshotPhysicsVolumeArt.Paint(p, pieces, view);
                });
                double ms = Ms(Stopwatch.GetTimestamp() - t0);
                most = Math.Max(most, calls);
                if (f >= 40)
                {
                    (f % 40 == 0 ? cuts : frame).Add(ms);
                }
            }

            Console.WriteLine($"slingshot+ {name}, six breaks at once ({string.Join(", ", broken.Select(b => b.Kind))}) while the rest tumbles: the frame that cuts them {cuts.Average():0.0} ms (most {cuts.Max():0.0}; the six cuts {Median(cutting):0.0}), the frames after it median {Median(frame):0.0} ms p95 {High(frame):0.0} ms, on Android at most about {most} JNI calls");

            static bool SlingshotFormsBreaks(VolumeItem item) => PhysicsItems.Of(item.Kind).Hits is 1 or 2;
        }

        /// <summary>
        /// What a shot asks for that was not made before it (<c>--slingshot-ahead</c>): a phone holds the whole frame until a missing picture is
        /// made, so at the release or the strike the page would freeze. Each table is warmed as the page does and drawn at rest, then played
        /// by the casual bot, every picture asked for noted, and every form built that the table's preparation left out. The passage to the next table
        /// (the page itself, <see cref="SlingshotPhysicsSession.Pass"/>) is played and held to the same, with what the page asked for ahead while the table was
        /// played. The exit code is 1 when a shot or a passage met one for the first time.
        /// </summary>
        public static int Ahead()
        {
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            string data = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "bloomlings-preview", "slingshot-ahead");
            if (System.IO.Directory.Exists(data))
            {
                System.IO.Directory.Delete(data, recursive: true);
            }

            System.IO.Directory.CreateDirectory(data);
            DesignApp app = Fixtures.SlingshotPage(PlaytestContent.Load(), p, data);
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            var ahead = new HashSet<string>(StringComparer.Ordinal);
            var late = new SortedDictionary<string, string>(StringComparer.Ordinal);
            SkiaPainter.Warms = true;
            for (int s = 0; s < Stages.Count; s++)
            {
                SlingshotPhysicsSession session = app.SlingshotPhysics;
                session.Show(s, Stages);
                var random = new Random(5 + s);
                float now = 0f;
                session.Update(now);
                p.Asked = ahead;
                session.Warm(p);
                p.BeginFrame();
                SlingshotPhysicsScreen.Moment(p, r, session);
                // The page as a whole at rest, for its passage; it has the forms of this table and the next one built.
                bool warmed = false;
                var page = new HashSet<string>(ahead, StringComparer.Ordinal);
                Page(page);
                session.Prepared!.Wait();
                int shots = 0, asked = ahead.Count, forms = VolumeForms.Held().Count;
                for (; shots < 20 && session.Game.Items.Count > 0; shots++)
                {
                    session.Game.AddAcorns(1);
                    (float u, float v) = SlingshotPhysicsBot.Casual(session.Game, random);
                    bool taken = session.FireAt(u, v);
                    // Every other shot the next one leaves while this one's things still fall, as in a hurry.
                    int most = shots % 2 == 0 ? (int)(SlingshotPhysicsLook.ReloadSeconds * 30f) : 200;
                    for (int f = 0; f < most && taken && (session.Game.Busy || f < 30); f++)
                    {
                        session.Update(now += 1f / 30f);
                        p.BeginFrame();
                        p.Asked = new HashSet<string>(StringComparer.Ordinal);
                        SlingshotPhysicsScreen.Moment(p, r, session);
                        foreach (string key in p.Asked.Where(k => ahead.Add(k)))
                        {
                            late[key] = $"table {s + 1}, shot {shots + 1}, {session.Game.Time - (session.Game.Strike?.FiredAt ?? 0f):0.00} s after it left";
                        }
                    }

                    if (!warmed && !session.Game.StageCleared && session.Game.Items.Count * 3 <= Stages[s].Placements.Count * 2)
                    {
                        warmed = true;
                        Page(page);
                    }
                }

                if (VolumeForms.Held().Count is int held && held > forms)
                {
                    late[$"{held - forms} forms of table {s + 1}"] = "built on the drawing thread, never by the table's preparation";
                }

                Console.WriteLine($"slingshot+ table {s + 1}: {asked} pictures so far made before its shots, {shots} shots played, {session.Game.Items.Count} things left");
                if (s + 1 < Stages.Count)
                {
                    page.UnionWith(ahead);
                    if (!warmed)
                    {
                        Page(page);
                    }

                    Passage(s, page);
                }
            }

            // The page's next frame, what it asks for noted in <asked>.
            void Page(HashSet<string> asked)
            {
                p.Asked = asked;
                p.Now += 1f / 60f;
                p.BeginFrame();
                app.Draw(p, 1f / 60f);
            }

            // The way out of table <s>: the page until the next table is on and at rest.
            void Passage(int s, HashSet<string> known)
            {
                SlingshotPhysicsSession session = app.SlingshotPhysics;
                Fixtures.EmptyTable(session);
                int forms = VolumeForms.Held().Count, frames = 0;
                for (; frames < 400 && (session.PassageFrom != s || session.Passage(app.Now) != null || session.Game.Stage == s); frames++)
                {
                    var now = new HashSet<string>(StringComparer.Ordinal);
                    p.Idle = new HashSet<string>(StringComparer.Ordinal);
                    Page(now);
                    // Neither holds the page: Twig's frames, asked for ahead of his motion, and the bar's fill, which shows its nearest made size as it grows.
                    foreach (string key in now.Where(k => !k.Contains(OwnerPictures.TwigSling, StringComparison.Ordinal) && !k.StartsWith("ui.minigame.progress.fill", StringComparison.Ordinal) && known.Add(k)))
                    {
                        late[key] = $"the passage out of table {s + 1}, {app.Now - session.PassageAt - SlingshotPassage.Hold:0.00} s after its first motion";
                    }

                    if (session.PassageAt >= 0f && session.Passage(app.Now) is float at && VolumeForms.Held().Count is int held && held > forms)
                    {
                        late[$"{held - forms} forms in the passage out of table {s + 1}"] = $"built during the show, {at:0.00} s after its first motion, never by the table's preparation";
                        forms = held;
                    }

                    known.UnionWith(p.Idle);
                }

                p.Idle = null;

                if (session.Game.Stage != s + 1)
                {
                    late[$"table {s + 2}"] = "not on after the passage";
                }

                Console.WriteLine($"slingshot+ the passage out of table {s + 1}: {frames} frames, {known.Count} pictures known");
            }

            foreach (KeyValuePair<string, string> one in late)
            {
                Console.WriteLine("WRONG: " + one.Key + " first asked for in play: " + one.Value);
            }

            Console.WriteLine(late.Count == 0 ? "slingshot+: every picture and form of a shot is made before it" : $"slingshot+: {late.Count} things would hold a phone's frame in the middle of a shot");
            return late.Count == 0 ? 0 : 1;
        }

        /// <summary>What the pictures and the forms of all six tables hold: the sheets and light pictures as bitmaps, the forms' arrays.</summary>
        private static void Memory()
        {
            var textures = new HashSet<int>();
            var forms = new HashSet<VolumeModel>();
            for (int s = 0; s < Stages.Count; s++)
            {
                var renderer = SlingshotPhysicsVolumeArt.NewRenderer();
                var own = new HashSet<int>();
                foreach (VolumeItem item in Table(s))
                {
                    for (int damage = 0; damage < PhysicsItems.Of(item.Kind).Hits || damage == 0; damage++)
                    {
                        renderer.Begin();
                        renderer.Add(item.With(damage, damage, 0f));
                        SlingshotPhysicsVolumeArt.AddAcorn(renderer, 1f, 3f, 0f, 0.4f, PhysicsRotation.Identity);
                        VolumeDrawList list = renderer.Build();
                        for (int c = 0; c < list.Count; c++)
                        {
                            if (list[c].Op == VolumeOp.Mesh)
                            {
                                own.Add(list[c].Texture);
                            }
                        }

                        if (VolumeForms.Of(SlingshotPhysicsVolumeArt.Look, item.With(damage, damage, 0f)) is { } form)
                        {
                            forms.Add(form);
                        }
                    }
                }

                Console.WriteLine($"slingshot+ table {s + 1}'s pictures: {own.Count}, {Bytes(own) / 1048576.0:0.0} MB");
                textures.UnionWith(own);
            }

            foreach (VolumeTexture made in textures.Select(SlingshotPhysicsMatcaps.Get).Where(t => t.Picture < 0 && t.Width * t.Height > 64 * 64).OrderByDescending(t => t.Width * t.Height))
            {
                // What each takes to paint on every core and on one, and whether both paint the same.
                UiRaster.ParallelRows = false;
                long t0 = Stopwatch.GetTimestamp();
                byte[] rgba = made.Render!(made.Width, made.Height);
                long t1 = Stopwatch.GetTimestamp();
                UiRaster.ParallelRows = true;
                bool same = made.Render!(made.Width, made.Height).AsSpan().SequenceEqual(rgba);
                Console.Write($"{(same ? string.Empty : "WRONG, not the same on one core: ")}{made.Key} {made.Width}x{made.Height} in {Ms(Stopwatch.GetTimestamp() - t1):0} ms ({Ms(t1 - t0):0} on one core); ");
            }

            Console.WriteLine();
            Console.WriteLine($"slingshot+ all six tables: {textures.Count} made pictures {Bytes(textures) / 1048576.0:0.0} MB, {forms.Count} forms {forms.Sum(f => f.Bytes) / 1048576.0:0.0} MB");

            // As the page goes through them: a table's forms and the next one's, what only earlier tables wore let go.
            for (int s = 0, first = 0; s < Stages.Count; s++)
            {
                int next = first + Stages[s].Placements.Count, stage = s, from = first;
                long t0 = Stopwatch.GetTimestamp();
                SlingshotPhysicsVolumeArt.Prepare(SlingshotPhysicsBreaks.Things(Stages, s, first), () => SlingshotPhysicsBreaks.Things(Stages, stage + 1, next), SlingshotPhysicsScreen.Tables(Stages, s)).Wait();
                (int count, long bytes) = VolumeForms.Held();
                Console.WriteLine($"slingshot+ on table {s + 1} the page keeps {count} forms (its own and the next one's, whole, struck and broken), {bytes / 1048576.0:0.0} MB, made in {Ms(Stopwatch.GetTimestamp() - t0):0} ms");
                first = next;
            }

            static long Bytes(IEnumerable<int> ids) => ids.Select(SlingshotPhysicsMatcaps.Get).Where(t => t.Picture < 0).Sum(t => 4L * t.Width * t.Height);
        }

        /// <summary>The mesh calls of a list as the page's painter joins them, and what they draw.</summary>
        private static int Calls(VolumeDrawList list, out string roles)
        {
            int calls = 0;
            var by = new SortedDictionary<string, int>();
            VolumeCommand? last = null;
            for (int c = 0; c < list.Count; c++)
            {
                VolumeCommand command = list[c];
                if (command.Op == VolumeOp.Path)
                {
                    continue;
                }

                if (command.Op == VolumeOp.Mesh && !(last is { } before && SlingshotPhysicsVolumeArt.Joins(before, command)))
                {
                    calls++;
                    string role = command.Role.ToString();
                    by[role] = (by.TryGetValue(role, out int n) ? n : 0) + 1;
                }

                last = command.Op == VolumeOp.Mesh ? command : null;
            }

            roles = string.Join(", ", by.Select(r => r.Key + " " + r.Value));
            return calls;
        }

        /// <summary>The APK painter's calls into the system for a list: 15 a mesh, one a path point and six a path.</summary>
        private static int Jni(VolumeDrawList list)
        {
            int jni = Calls(list, out _) * 15;
            for (int c = 0; c < list.Count; c++)
            {
                VolumeCommand command = list[c];
                if (command.Op != VolumeOp.Mesh && command.Op != VolumeOp.Anchor && command.Op != VolumeOp.Path)
                {
                    jni += 6 + (command.Op == VolumeOp.Disc || command.Op == VolumeOp.Ring ? 1 : command.Count);
                }
            }

            return jni;
        }

        /// <summary>A packed table of 44 things two rows deep and four layers high, of the kinds the sample forms draw too.</summary>
        public static List<VolumeItem> Packed()
        {
            var items = new List<VolumeItem>();
            void Row(PhysicsItemKind kind, int count, float step, float z, float floor, float turn = 0f)
            {
                float h = PhysicsVolumes.Size(kind).Height;
                for (int i = 0; i < count; i++)
                {
                    float x = PhysicsView.Mid + ((i - ((count - 1) / 2f)) * step);
                    items.Add(new VolumeItem(kind, x, floor + (h / 2f), z, PhysicsRotation.About(0f, 1f, 0f, turn * (i - 1)), id: items.Count));
                }
            }

            float crate = PhysicsVolumes.Size(PhysicsItemKind.Crate).Height, jar = PhysicsVolumes.Size(PhysicsItemKind.Jar).Height, brick = PhysicsVolumes.Size(PhysicsItemKind.Brick).Height;
            foreach (float z in new[] { 0.51f, -0.51f })
            {
                Row(PhysicsItemKind.Crate, 5, 1.05f, z, 0f);
                Row(PhysicsItemKind.Jar, 6, 0.84f, z, crate);
                Row(PhysicsItemKind.Brick, 5, 0.92f, z, crate + jar);
            }

            float top = crate + jar + brick;
            Row(PhysicsItemKind.HoneyPot, 2, 2.6f, 0.45f, top);
            Row(PhysicsItemKind.Birdhouse, 1, 1f, 0.4f, top);
            Row(PhysicsItemKind.WateringCan, 1, 1f, -0.52f, top);
            Row(PhysicsItemKind.Boot, 2, 3.9f, -0.5f, top, 0.4f);
            Row(PhysicsItemKind.Cup, 4, 1.02f, -0.62f, top + 0.001f, 0.5f);
            Row(PhysicsItemKind.Plate, 2, 3.2f, 0.5f, top);
            return items;
        }

        private static void Time(string name, List<VolumeItem> items, IVolumeLook look, int frames, int stage = 0)
        {
            using var p = new SkiaPainter(1080, 2340, new Insets(110, 63));
            SlingshotRegions r = SlingshotPhysicsLook.Page(ScreenLayout.SafeArea(p.Width, p.Height, p.Insets), p.U(1f));
            VolumeViewport view = SlingshotPhysicsLook.View(r);
            foreach (bool moving in new[] { false, true })
            {
                VolumeRenderer renderer = new VolumeRenderer(look), dark = new VolumeRenderer(look) { Sun = false };
                var bare = new List<double>();
                var build = new List<double>();
                var paint = new List<double>();
                var raster = new List<double>();
                double first = 0.0;
                var random = new Random(3);
                (float X, float Y, float Z, float Speed)[] spins = items.Select(_ => ((float)random.NextDouble() - 0.5f, (float)random.NextDouble() - 0.5f, (float)random.NextDouble() - 0.5f, 0.04f + (0.08f * (float)random.NextDouble()))).ToArray();
                VolumeDrawList list = renderer.List;
                void Fill(VolumeRenderer r, int f)
                {
                    r.Begin();
                    if (ReferenceEquals(look, SlingshotPhysicsVolumeArt.Look))
                    {
                        SlingshotPhysicsScreen.AddTables(r, Stages[stage].Boards, stage);
                    }
                    else
                    {
                        SlingshotPhysicsVolumeArt.AddTable(r);
                    }

                    for (int i = 0; i < items.Count; i++)
                    {
                        VolumeItem item = items[i];
                        (float x, float y, float z, float speed) = spins[i];
                        r.Add(moving ? new VolumeItem(item.Kind, item.X + (((i % 5) - 2) * 0.001f * Math.Max(0, f)), item.Y, item.Z, PhysicsRotation.About(x, y, z, (f + 30) * speed).After(item.Rotation), item.Span, design: item.Design, id: item.Id, moving: true) : item);
                    }

                }

                for (int f = -30; f < frames; f++)
                {
                    p.BeginFrame();
                    if (moving && f >= 0)
                    {
                        // The same frame without the sun's shadows, by turns with it: what they cost.
                        long d0 = Stopwatch.GetTimestamp();
                        Fill(dark, f);
                        dark.Build();
                        bare.Add(Ms(Stopwatch.GetTimestamp() - d0));
                    }

                    long t0 = Stopwatch.GetTimestamp();
                    Fill(renderer, f);
                    list = renderer.Build();
                    long t1 = Stopwatch.GetTimestamp();
                    SlingshotPhysicsVolumeArt.PaintKept(p, renderer, view);
                    long t2 = Stopwatch.GetTimestamp();
                    if (f == -30)
                    {
                        first = Ms(t1 - t0);
                    }

                    if (f >= 0)
                    {
                        p.Snapshot().Dispose();
                        build.Add(Ms(t1 - t0));
                        paint.Add(Ms(t2 - t1));
                        raster.Add(Ms(Stopwatch.GetTimestamp() - t2));
                    }
                }

                int calls = Calls(list, out string roles), vertices = 0, indices = 0, paths = 0, pathPoints = 0;
                for (int c = 0; c < list.Count; c++)
                {
                    VolumeCommand command = list[c];
                    if (command.Op == VolumeOp.Mesh)
                    {
                        vertices += command.Count;
                        indices += command.IndexCount;
                    }
                    else if (command.Op != VolumeOp.Anchor && command.Op != VolumeOp.Path)
                    {
                        paths++;
                        pathPoints += command.Op == VolumeOp.Disc || command.Op == VolumeOp.Ring ? 1 : command.Count;
                    }
                }

                int jni = Jni(list);
                Console.WriteLine($"slingshot+ {name} ({(moving ? "every item tumbling" : "at rest")}): {items.Count} items, {list.Count} commands, {calls} mesh calls ({roles}; {vertices} vertices, {indices} indices), {paths} paths ({pathPoints} points), {renderer.Reused} solids reused, {renderer.Turned} forms turned");
                Console.WriteLine($"  renderer  median {Median(build):0.000} ms  mean {build.Average():0.000} ms  p95 {High(build):0.000} ms  (first frame {first:0.0} ms{(moving ? $"; without the sun's shadows median {Median(bare):0.000} ms" : string.Empty)})");
                Console.WriteLine($"  painting  median {Median(paint):0.000} ms  mean {paint.Average():0.000} ms (recording the draw calls; at rest the kept drawing)");
                Console.WriteLine($"  raster    median {Median(raster):0.000} ms (the recording into 1080 x 2340 pixels)");
                Console.WriteLine($"  together  median {Median(build.Zip(paint, (a, b) => a + b).ToList()):0.000} ms  p95 {High(build.Zip(paint, (a, b) => a + b).ToList()):0.000} ms renderer + painting");
                Console.WriteLine($"  on Android about {jni} JNI calls a frame (15 a mesh, one a path point, six a path){(moving ? "" : "; kept at rest: a few dozen")}");
            }
        }

        private static double Ms(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

        /// <summary>What 95 of a hundred frames stay under.</summary>
        private static double High(List<double> values) => values.OrderBy(v => v).ElementAt((int)(values.Count * 0.95));

        private static double Median(List<double> values)
        {
            var sorted = values.OrderBy(v => v).ToList();
            return sorted[sorted.Count / 2];
        }
    }
}
