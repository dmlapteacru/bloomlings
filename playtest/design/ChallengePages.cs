using System;
using System.Collections.Generic;
using Bloomlings.Client.Meta.MiniGames;
using Bloomlings.Client.UI.Design;
using Bloomlings.Core.Rounds;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// What the two challenge pages draw alike: the owner's video as the scene (<see cref="ChallengeReel"/>, streamed without ever holding the page), the
    /// header, a challenge's picture, words and little bar.
    /// </summary>
    internal static class ChallengePages
    {
        /// <summary>The scene's frames asked for ahead of the one shown, how many just before it may stand in for it, and its pictures by the painter's names.</summary>
        private const int FramesAhead = 8, FramesBehind = 10;

        private static readonly Dictionary<string, string> s_frames = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly List<string> s_ask = new List<string>();
        private static IPainter? s_painter;
        private static bool s_ready;

        private static readonly Action s_look = () =>
        {
            foreach (string name in s_ask)
            {
                s_ready &= s_painter!.SpriteSize(name) != null;
            }
        };

        private static string Frame(string name)
        {
            if (!s_frames.TryGetValue(name, out string? full))
            {
                s_frames[name] = full = PainterBase.HeroMotionPrefix + name;
            }

            return full;
        }

        /// <summary>Whether every picture asked for is decoded; one that is not is asked for without holding the page.</summary>
        private static bool Ready(IPainter p)
        {
            (s_painter, s_ready) = (p, true);
            if (p is ITransientPictures passing)
            {
                passing.Transient(s_look);
            }
            else
            {
                s_look();
            }

            s_ask.Clear();
            return s_ready;
        }

        /// <summary>
        /// The scene <paramref name="scene"/> as <paramref name="at"/> says for this moment (its argument: seconds from now), its own sides mirrored beside it on a wider
        /// screen. A frame still being read leaves the last whole one standing; the frames of the next moments are asked for ahead.
        /// </summary>
        public static void Scene(IPainter p, ChallengeSession s, ChallengeReel reel, Box screen, Box scene, Func<float, (ReelPose Pose, ReelPose? Over, float Alpha)> at)
        {
            (ReelPose pose, ReelPose? over, float alpha) = at(0f);
            string frame = Frame(reel.Name(pose.Index));
            string? plate = reel.Plate(pose.Clip) is string still ? Frame(still) : null;
            s_ask.Add(frame);
            if (plate != null)
            {
                s_ask.Add(plate);
            }

            if (s.ShownFrame == null || Ready(p))
            {
                (s.ShownFrame, s.ShownPlate, s.ShownClip) = (frame, plate, pose.Clip);
            }
            else
            {
                // A phone that reads slower than the scene plays: the latest of the frames just before that is there, so the scene goes on a little late.
                over = null;
                for (int k = 1; k <= FramesBehind; k++)
                {
                    ReelPose before = at(-k / ChallengeReel.Fps).Pose;
                    string late = Frame(reel.Name(before.Index));
                    string? behind = reel.Plate(before.Clip) is string its ? Frame(its) : null;
                    if (late == s.ShownFrame)
                    {
                        break;
                    }

                    s_ask.Add(late);
                    if (behind != null)
                    {
                        s_ask.Add(behind);
                    }

                    if (Ready(p))
                    {
                        (s.ShownFrame, s.ShownPlate, s.ShownClip) = (late, behind, before.Clip);
                        break;
                    }
                }
            }

            s_ask.Clear();
            Whole(p, screen, scene, s.ShownClip!, s.ShownFrame, s.ShownPlate);
            if (over is ReelPose next && alpha > 0f)
            {
                Over(p, reel, screen, scene, next, alpha);
            }

            for (int k = 1; k <= FramesAhead; k++)
            {
                (ReelPose soon, ReelPose? after, _) = at(k / ChallengeReel.Fps);
                s_ask.Add(Frame(reel.Name(soon.Index)));
                if (reel.Plate(soon.Clip) is string behind)
                {
                    s_ask.Add(Frame(behind));
                }

                if (after is ReelPose a)
                {
                    s_ask.Add(Frame(reel.Name(a.Index)));
                }
            }

            Ready(p);
        }

        /// <summary>The ground going on under the scene down to the screen's end: seen once the panel is gone.</summary>
        public static void Foot(IPainter p, Box screen, Box scene, string picture)
        {
            float k = scene.Width / ChallengeReelData.Width;
            var foot = new Box(scene.Left, scene.Bottom - 1f, scene.Right, scene.Bottom - 1f + (ChallengeLook.FootRows * k));
            if (foot.Left > screen.Left + 0.5f)
            {
                p.PushSquash(-1f, 1f, foot.Left, foot.CenterY);
                p.Sprite(picture, foot);
                p.PopTransform();
                p.PushSquash(-1f, 1f, foot.Right, foot.CenterY);
                p.Sprite(picture, foot);
                p.PopTransform();
            }

            p.Sprite(picture, foot);
        }

        /// <summary>A pose over the one that stands, <paramref name="alpha"/> of it, once its picture is there.</summary>
        private static void Over(IPainter p, ChallengeReel reel, Box screen, Box scene, ReelPose pose, float alpha)
        {
            string frame = Frame(reel.Name(pose.Index));
            string? plate = reel.Plate(pose.Clip) is string still ? Frame(still) : null;
            s_ask.Add(frame);
            if (plate != null)
            {
                s_ask.Add(plate);
            }

            if (Ready(p))
            {
                p.PushAlpha(alpha);
                Whole(p, screen, scene, pose.Clip, frame, plate);
                p.PopAlpha();
            }
        }

        private static void Whole(IPainter p, Box screen, Box scene, ReelClip clip, string frame, string? plate)
        {
            if (scene.Left > screen.Left + 0.5f)
            {
                p.PushSquash(-1f, 1f, scene.Left, scene.CenterY);
                One(p, scene, clip, frame, plate);
                p.PopTransform();
            }

            if (scene.Right < screen.Right - 0.5f)
            {
                p.PushSquash(-1f, 1f, scene.Right, scene.CenterY);
                One(p, scene, clip, frame, plate);
                p.PopTransform();
            }

            One(p, scene, clip, frame, plate);
        }

        private static void One(IPainter p, Box scene, ReelClip clip, string frame, string? plate)
        {
            if (plate != null)
            {
                p.Sprite(plate, scene);
            }

            float k = scene.Height / ChallengeReelData.Height;
            p.Sprite(frame, new Box(scene.Left, scene.Top + (clip.Top * k), scene.Right, scene.Top + (clip.Bottom * k)));
        }

        /// <summary>
        /// The header across the whole screen (the owner's word and screenshot of 2026-12-29; its picture by tools/challenges/plates.py), and on it the info button, the owner's title,
        /// the close, and the time left in its tab; <paramref name="field"/> draws what lies under the title.
        /// </summary>
        public static void Header(IPainter p, DesignApp app, Box hat, string plate, Box info, Box logo, Box close, Box timer, string picture, string slot, Func<Explainer> how, string left, Rgba ink, Action? field = null)
        {
            p.Mark("ui.challenge.header");
            p.Sprite(plate, hat);
            field?.Invoke();
            Kit.InfoButton(p, info.CenterX, info.CenterY, info.Width, () => app.OpenExplainer(how()));
            p.Mark(slot);
            HowToPlay.Fit(p, picture, logo);
            Kit.RoundButton(p, close.CenterX, close.CenterY, close.Width, "ui.close", app.CardClose);
            Timer(p, timer, left, ink);
        }

        /// <summary>The panel of the header's material, down to the screen's end.</summary>
        public static void Plate(IPainter p, Box screen, Box plate, string picture, Rgba body)
        {
            p.Mark("ui.challenge.panel");
            if (plate.Bottom < screen.Bottom + 1f)
            {
                p.FillRect(new Box(screen.Left, plate.Bottom - 2f, screen.Right, screen.Bottom + 2f), body);
            }

            p.Sprite(picture, plate);
        }

        /// <summary>A cream field or card in the two outlines all of a page has: the gold (green round the one that is on), and the page's dark one round it.</summary>
        public static void Framed(IPainter p, Box box, float radius, float unit, Rgba ink, ColorSet? set = null, bool on = false)
        {
            Outlined(p, box, radius, unit, ink, on);
            Kit.RaisedRow(p, box, radius, set);
        }

        /// <summary>The two outlines round a box.</summary>
        public static void Outlined(IPainter p, Box box, float radius, float unit, Rgba ink, bool on = false)
        {
            p.FillRound(new Box(box.Left - (10f * unit), box.Top - (10f * unit), box.Right + (10f * unit), box.Bottom + (11f * unit)), radius + (10f * unit), ink);
            p.FillRound(box.Inset(-7f * unit), radius + (7f * unit), on ? C.ButtonPrimary : C.ChallengeGold);
        }

        /// <summary>Light letters in the page's dark outline, on its panel.</summary>
        public static void Bright(IPainter p, string text, float cx, float cy, float size, float room, Rgba ink, bool left = false)
        {
            p.Mark("font.shop");
            var look = new TextLook(C.TextOnColor, C.CreamFace, ink, 0.075f, 0.035f, 0.12f);
            float scale = size / p.U(NavigationSkin.Balance.Size);
            if (left)
            {
                p.TextLeft(text, cx, cy, NavigationSkin.Balance, look.FillTop, room, scale, look);
            }
            else
            {
                p.Text(text, cx, cy, NavigationSkin.Balance, look.FillTop, room, scale, look);
            }
        }

        /// <summary>A place sunk a little into the panel, for a title or a count.</summary>
        public static void Sunk(IPainter p, Box box, float unit, Rgba ink)
        {
            p.FillRound(box, box.Height * 0.42f, ink.WithAlpha(0.42f));
            p.StrokeRound(box, box.Height * 0.42f, 3f * unit, C.TextOnColor.WithAlpha(0.22f));
        }

        /// <summary>The time left in the header's tab: the stopwatch and light letters on the header's own colour.</summary>
        public static void Timer(IPainter p, Box box, string text, Rgba ink)
        {
            p.Mark("ui.offer.timer");
            Sunk(p, box, box.Height / 58f, ink);
            Box watch = Box.FromCenter(box.Left + (box.Height * 0.66f), box.CenterY - (0.02f * box.Height), box.Height * 0.78f, box.Height * 0.78f);
            p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), C.MedalGold, C.CreamFace, C.InkBrown));
            Bright(p, text, (watch.Right + box.Right - (0.22f * box.Height)) / 2f, box.CenterY - (0.02f * box.Height), 0.64f * box.Height, box.Right - watch.Right - (0.30f * box.Height), ink);
        }

        /// <summary>The game's plain brown letters <paramref name="size"/> pixels big.</summary>
        public static void Letters(IPainter p, string text, float cx, float cy, float size, float room, Rgba color)
        {
            p.Mark("font.shop");
            p.Text(text, cx, cy, NavigationSkin.Balance, color, room, size / p.U(NavigationSkin.Balance.Size), TextLook.Plain(color));
        }

        /// <summary>A challenge's own bar with its count on it, filled to <paramref name="share"/>.</summary>
        public static void Bar(IPainter p, Box box, float share, string text)
        {
            p.Mark("ui.progress.bar");
            Box well = UiRaster.ProgressWell(box);
            ProgressBars.ChannelAndFill(p, box, well.Left + (well.Width * Math.Max(0f, Math.Min(1f, share))), ProgressTints.Green, "ui.challenge.bar");
            ProgressBars.OnBar(p, box, box.CenterX, box.Width * 0.9f, text);
        }

        private static readonly Dictionary<(ChallengeTask, int, int), List<string>> s_lines = new Dictionary<(ChallengeTask, int, int), List<string>>();

        /// <summary>A challenge's words on at most <paramref name="most"/> lines in <paramref name="box"/>, in its middle or from its left.</summary>
        public static void Words(IPainter p, ChallengeTask task, Box box, float size, int most, bool left = false)
        {
            float scale = size / p.U(NavigationSkin.Balance.Size), line = size * 1.02f;
            if (!s_lines.TryGetValue((task, (int)box.Width, most), out List<string>? lines))
            {
                s_lines[(task, (int)box.Width, most)] = lines = EndCards.Lines(p, Said(task), NavigationSkin.Balance, box.Width / scale, most);
            }

            p.Mark("font.shop");
            float y = box.CenterY - ((lines.Count - 1) * line / 2f);
            foreach (string text in lines)
            {
                if (left)
                {
                    p.TextLeft(text, box.Left, y, NavigationSkin.Balance, C.InkBrown, box.Width, scale, TextLook.Plain(C.InkBrown));
                }
                else
                {
                    p.Text(text, box.CenterX, y, NavigationSkin.Balance, C.InkBrown, box.Width, scale, TextLook.Plain(C.InkBrown));
                }

                y += line;
            }
        }

        /// <summary>What a challenge asks for.</summary>
        internal static string Said(ChallengeTask task)
        {
            string key = task.Kind switch
            {
                ChallengeKind.Levels => "challenge.levels",
                ChallengeKind.HardLevels => "challenge.hard",
                ChallengeKind.FirstTry => "challenge.first_try",
                ChallengeKind.Cubes => "challenge.cubes",
                ChallengeKind.Flowers => "challenge.flowers",
                ChallengeKind.SlingshotTables => "challenge.slingshot",
                ChallengeKind.GardenBeds => "challenge.garden",
                ChallengeKind.NectarRecipes => "challenge.nectar",
                ChallengeKind.DropletPoints => "challenge.droplet",
                _ => "challenge.treasure",
            };
            return task.Target == 1 ? PlaytestText.T(key + ".one") : PlaytestText.F(key, NumberText.Group(task.Target));
        }

        /// <summary>A challenge's picture: what it is about, from the game's own art.</summary>
        public static void Icon(IPainter p, ChallengeKind kind, Box box)
        {
            p.Mark("ui.challenge.icon");
            float w = box.Width, h = box.Height;
            Box Part(float x, float y, float side) => Box.FromCenter(box.Left + (x * w), box.Top + (y * h), side * w, side * h);
            switch (kind)
            {
                case ChallengeKind.Levels:
                    HowToPlay.Board(p, box.Inset(0.04f * w), check: true);
                    break;
                case ChallengeKind.HardLevels:
                    HowToPlay.Board(p, new Box(box.Left + (0.10f * w), box.Top, box.Right - (0.10f * w), box.Top + (0.80f * h)), check: false);
                    Box sign = new Box(box.Left - (0.02f * w), box.Bottom - (0.40f * h), box.Right + (0.02f * w), box.Bottom);
                    p.Sprite(NavigationSkin.LevelSign(LevelTone.Hard), sign);
                    Letters(p, PlaytestText.T("challenge.hard_sign"), sign.CenterX, sign.CenterY + (0.01f * h), 0.20f * h, 0.62f * w, C.TextOnColor);
                    break;
                case ChallengeKind.FirstTry:
                    HowToPlay.Board(p, new Box(box.Left + (0.14f * w), box.Top, box.Right - (0.02f * w), box.Top + (0.84f * h)), check: false);
                    Box medal = Part(0.28f, 0.70f, 0.60f);
                    HowToPlay.Fit(p, OwnerPictures.GardenRace("place1"), medal);
                    Letters(p, "1", medal.CenterX, medal.CenterY, 0.60f * medal.Height, medal.Width, C.InkBrown);
                    break;
                case ChallengeKind.Cubes:
                    BoardCubeLook look = ClearPreview.BoxCubes;
                    Kit.BoardCube(p, ClearPainter.CubeAt(box.Left + (0.50f * w), box.Top + (0.27f * h), 0.44f * w, look), RoundMaterial.All[7], look);
                    Kit.BoardCube(p, ClearPainter.CubeAt(box.Left + (0.26f * w), box.Top + (0.70f * h), 0.44f * w, look), RoundMaterial.All[0], look);
                    Kit.BoardCube(p, ClearPainter.CubeAt(box.Left + (0.74f * w), box.Top + (0.70f * h), 0.44f * w, look), RoundMaterial.All[2], look);
                    break;
                case ChallengeKind.Flowers:
                    HowToPlay.Fit(p, OwnerPictures.NectarIngredientPicture(NectarIngredient.Hibiscus), box.Inset(0.02f * w));
                    break;
                case ChallengeKind.SlingshotTables:
                    HowToPlay.Fit(p, "bubble-slingshot", box);
                    break;
                case ChallengeKind.GardenBeds:
                    HowToPlay.Fit(p, OwnerPictures.GardenTile, new Box(box.Left, box.Top + (0.38f * h), box.Left + (0.62f * w), box.Bottom));
                    HowToPlay.Fit(p, OwnerPictures.GardenShovel, new Box(box.Left + (0.16f * w), box.Top, box.Right, box.Top + (0.88f * h)));
                    break;
                case ChallengeKind.NectarRecipes:
                    HowToPlay.Fit(p, OwnerPictures.NectarJar, box);
                    break;
                case ChallengeKind.DropletPoints:
                    HowToPlay.Fit(p, OwnerPictures.DropletDrop, Part(0.52f, 0.24f, 0.46f));
                    HowToPlay.Fit(p, OwnerPictures.DropletPot, Part(0.50f, 0.68f, 0.64f));
                    break;
                default:
                    HowToPlay.Fit(p, OwnerPictures.TreasurePrefix + "scroll", Part(0.46f, 0.42f, 0.92f));
                    HowToPlay.Fit(p, OwnerPictures.TreasurePrefix + "die", Part(0.76f, 0.74f, 0.48f));
                    break;
            }
        }

        /// <summary>
        /// Once the page stands: what a tap, a done challenge or the next one brings is made meanwhile, part after part, one a frame, so nothing in a show is ever
        /// waited for.
        /// </summary>
        public static void Ahead(IPainter p, ChallengeSession s, int parts, Action<int> part)
        {
            if (s.Shown > 0.1f && s.Warmed < parts && p is IPictureWarmer { WarmsPictures: true } warmer)
            {
                int step = s.Warmed++;
                warmer.Warm(() => part(step));
            }
        }

        /// <summary>Every challenge's picture at a size, and its bar with and without something in it.</summary>
        public static void Icons(IPainter p, Box icon, Box bar)
        {
            foreach (ChallengeKind kind in s_kinds)
            {
                Icon(p, kind, icon);
            }

            Bar(p, bar, 0.5f, "1/2");
        }

        private static readonly ChallengeKind[] s_kinds = (ChallengeKind[])Enum.GetValues(typeof(ChallengeKind));

        private static readonly Dictionary<MakeoverChest, List<RewardCards.Item>> s_held = new Dictionary<MakeoverChest, List<RewardCards.Item>>();

        /// <summary>What a chest holds, as its tooltip shows it.</summary>
        internal static List<RewardCards.Item> Held(IPainter p, MakeoverChest chest)
        {
            if (!s_held.TryGetValue(chest, out List<RewardCards.Item>? items))
            {
                s_held[chest] = items = new List<RewardCards.Item> { RewardCards.CoinsItem(p, chest.Coins) };
                items.AddRange(RewardCards.BoosterItems(chest.Boosters));
            }

            return items;
        }

        /// <summary>The tooltip of the chest tapped, over the page.</summary>
        internal static void Tips(IPainter p, ChallengeSession s, float now, Box room, Func<int, Box> chest, Func<int, MakeoverChest> held)
        {
            if (s.Tip.Shown < 0 && s.Tip.Gone < 0)
            {
                return;
            }

            RewardTips.Draw(p, s.Tip, now, k => RewardTipLook.Rewards(chest(k), room, p.U(1f), Held(p, held(k)).Count), (k, tip) => RewardTips.RewardsOn(p, Held(p, held(k)), tip));
        }
    }
}
