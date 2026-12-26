using System;
using System.Collections.Generic;
using System.Linq;
using Bloomlings.Client.Meta.Profile;
using Bloomlings.Client.Services.Save;
using Bloomlings.Client.Services.Feedback;
using Bloomlings.Client.UI.Design;
using C = Bloomlings.Client.UI.Design.DesignTokens.Colors;

namespace Bloomlings.Playtest.Design
{
    /// <summary>
    /// The Bloom Pass' reward cards and what stands round them, shared by the pass' page (<see cref="BloomPassScreen"/>) and the
    /// popups that open from a progress bar with rewards (<see cref="BloomRewardsCard"/>, <see cref="MiniGameStagesCard"/>), so one
    /// look serves them all (the owner's word of 2026-12-21: "this is the ideal; bring the popups to this format, the cream popup and
    /// the same cards as in the pass, in texture and structure"; since his word of 2026-12-22 the popups' cards are cream, still, and
    /// without the divider): the card stretched by its middle with a gold one's shimmer, beam and rising motes (the pass'), the count in the offers' letters, the check and the padlock over its corner, the numbered node, the gold
    /// divider with the padlock disc and the time left on the cream pill.
    /// </summary>
    internal static class RewardCards
    {
        /// <summary>The nodes' pictures by state: reached, the one being earned, ahead.</summary>
        private static readonly string[] s_chips = Array.ConvertAll(new[] { BloomRowState.Claimed, BloomRowState.Current, BloomRowState.Later }, st => PainterBase.DecorPrefix + OwnerPictures.BloomRewardsChip(st));

        /// <summary>The gold card (the pass' premium row's).</summary>
        public static readonly string Gold = PainterBase.DecorPrefix + OwnerPictures.BloomPassPremiumCard;

        /// <summary>A reward card's face: its picture stretched by its middle (a raised row while it is missing), a gold one's shimmer at <paramref name="shimmer"/> (negative for none).</summary>
        public static void Face(IPainter p, Box box, string picture, bool gold, float shimmer)
        {
            if (p.HasSprite(picture))
            {
                Kit.SlicedSprite(p, picture, box, BloomPassLook.CardSliceX, BloomPassLook.CardSliceY, BloomPassLook.CardBorderShare);
            }
            else
            {
                Kit.RaisedRow(p, box, box.Height * 0.2f, gold ? GardenLook.Orange : null);
            }

            if (gold)
            {
                Shimmer(p, box, shimmer);
            }
        }

        /// <summary>
        /// A gold card's shimmer at <paramref name="at"/> (0 to 1, negative between sweeps): a soft gold band with a white core,
        /// slanted, sweeping from the card's left to its right, clipped to the card and fading in and out.
        /// </summary>
        private static void Shimmer(IPainter p, Box card, float at)
        {
            if (at < 0f)
            {
                return;
            }

            p.Mark("ui.bloompass.fx");
            float h = card.Height;
            float x = card.Left - h + ((card.Width + (2f * h)) * at);
            float alpha = (float)Math.Sin(Math.PI * at);
            p.PushClipRound(card.Inset(h * 0.05f), h * 0.18f);
            p.PushRotate(22f, x, card.CenterY);
            p.FillRect(Box.FromCenter(x, card.CenterY, h * 0.42f, h * 2.4f), C.OfferLogoGoldTop.WithAlpha(0.35f * alpha));
            p.FillRect(Box.FromCenter(x, card.CenterY, h * 0.14f, h * 2.4f), Rgba.White.WithAlpha(0.55f * alpha));
            p.PopTransform();
            p.PopClip();
        }

        /// <summary>
        /// The soft gold beam behind a gold card (the owner's word of 2026-12-21, "as in the video"): rising from inside the card's
        /// top up through the gap above it, breathing; drawn before the cards, so only the part over the gap shows.
        /// </summary>
        public static void Beam(IPainter p, Box card, Box view, int seed, float now)
        {
            Box beam = BloomPassLook.Beam(card);
            if (beam.Bottom < view.Top || beam.Top > view.Bottom)
            {
                return;
            }

            p.Mark("ui.bloompass.fx");
            p.PushAlpha(BloomPassLook.BeamAlpha(now, seed));
            p.Picture(UiRaster.PassBeamKey, beam, (w, h) => UiRaster.PassBeam(w, h));
            p.PopAlpha();
        }

        /// <summary>
        /// The gold motes rising smoothly out of a gold card (the owner's word of 2026-12-21, "golden particles flying smoothly
        /// out of the cards, as in the video"): drawn behind the cards with the beams, so they come out from behind the card's top
        /// edge and fade as they reach the row above; one picture at the largest size, each mote scaled down from it.
        /// </summary>
        public static void Motes(IPainter p, Box card, Box view, int seed, float now)
        {
            if (card.Bottom < view.Top || card.Top - (card.Height * BloomPassLook.MoteRise) > view.Bottom)
            {
                return;
            }

            p.Mark("ui.bloompass.fx");
            float side = card.Height * BloomPassLook.MoteSize;
            for (int m = 0; m < BloomPassLook.Motes; m++)
            {
                if (!(BloomPassLook.Mote(seed, m, now) is BloomPassMote mote))
                {
                    continue;
                }

                float x = card.Left + (card.Width * mote.X), y = card.Top - (card.Height * mote.Y);
                p.PushAlpha(mote.Alpha);
                p.PushTransform(0f, 0f, mote.Scale, x, y);
                p.Picture(UiRaster.PassMoteKey, Box.FromCenter(x, y, side, side), (w, h) => UiRaster.PassMote(w, h));
                p.PopTransform();
                p.PopAlpha();
            }
        }

        /// <summary>The divider: the gold <paramref name="line"/> (as far as it has grown) and the padlock <paramref name="disc"/> at <paramref name="scale"/> of its size; <paramref name="k"/> screen pixels a mockup unit.</summary>
        public static void Divider(IPainter p, Box line, Box disc, float k, float scale, float alpha)
        {
            p.Mark("ui.bloompass.divider");
            p.PushAlpha(alpha);
            if (line.Width > line.Height)
            {
                float rim = 2.5f * k;
                p.FillRound(line.Offset(0f, 3f * k), line.Height / 2f, C.GardenShadow.WithAlpha(0.3f));
                p.FillRound(line.Inset(-rim), (line.Height / 2f) + rim, C.BloomPassDiscRim);
                p.FillRoundGradient(line, line.Height / 2f, C.BloomPassGlow, C.BloomPassLine);
            }

            if (scale > 0.01f)
            {
                Box d = disc.Scale(scale, scale);
                float rim = d.Width * 0.08f;
                p.FillCircle(d.CenterX, d.CenterY + (3f * k * scale), d.Width / 2f, C.GardenShadow.WithAlpha(0.35f));
                p.FillCircle(d.CenterX, d.CenterY, d.Width / 2f, C.BloomPassDiscRim);
                Box face = d.Inset(rim);
                p.FillRoundGradient(face, face.Width / 2f, C.BloomPassGlow, C.BloomPassLine);
                p.Shape("ui.lock", face.Scale(0.62f, 0.62f).Offset(0f, -face.Height * 0.02f), C.BloomPassDiscRim);
            }

            p.PopAlpha();
        }

        /// <summary>A reward's count in the offers' letters.</summary>
        public static void Count(IPainter p, string amount, Box box)
        {
            TextLook letters = NavigationSkin.TitleLetters;
            p.Text(amount, box.CenterX, box.CenterY, OfferLook.CountType, letters.FillTop, box.Width, box.Height * 0.86f / p.U(OfferLook.CountType.Size), letters);
        }

        /// <summary>The album's gold padlock fitted in <paramref name="box"/>; the drawn one while it is missing.</summary>
        public static void Padlock(IPainter p, Box box)
        {
            p.Mark("ui.album.padlock");
            string picture = PainterBase.AlbumPrefix + AlbumNotebook.PadlockPicture;
            if (p.SpriteSize(picture) is (int Width, int Height) size)
            {
                p.Sprite(picture, AlbumLook.Fit(box, size.Width, size.Height));
            }
            else
            {
                p.Shape("ui.lock", box, C.MedalGold);
            }
        }

        /// <summary>A tapped card's padlock swaying about its shackle (<see cref="RewardTipLook.Sway"/>).</summary>
        private static void Padlock(IPainter p, Box box, float turn, float scale)
        {
            float x = box.CenterX, y = box.Top + (box.Height * 0.2f);
            p.PushRotate(turn, x, y);
            p.PushTransform(0f, 0f, scale, x, y);
            Padlock(p, box);
            p.PopTransform();
            p.PopTransform();
        }

        /// <summary>The coins: the owner's coin heap that fits the amount, or the coin while it is missing.</summary>
        public static void Coins(IPainter p, Box box, int coins)
        {
            p.Mark("ui.offer.lead");
            string heap = ShopBodyDesign.CoinPack(OfferStyleLook.CoinPicture(coins));
            if (p.SpriteSize(heap) is (int Width, int Height) size)
            {
                float scale = Math.Min(box.Width / size.Width, box.Height / size.Height);
                p.Sprite(heap, Box.FromCenter(box.CenterX, box.CenterY, size.Width * scale, size.Height * scale));
                return;
            }

            Kit.Petal(p, box.Scale(0.85f, 0.85f));
        }

        /// <summary>
        /// A reward on a card: how its picture is drawn in a square box, its count's text, and where the picture shows in the box
        /// (its top and bottom as shares of it), so the count can lie on it (<see cref="BloomRewardsLook.Settle"/>).
        /// </summary>
        internal sealed record Item(Action<IPainter, Box> Draw, string Count, float Head, float Foot)
        {
            /// <summary>The chest it is (null: another reward).</summary>
            public ChestRig? Rig { get; init; }

            /// <summary>The same reward drawn <paramref name="scale"/> big about its box's middle.</summary>
            public Item Scaled(float scale) => new Item((p, box) => Draw(p, box.Scale(scale, scale)), Count, 0.5f + ((Head - 0.5f) * scale), 0.5f + ((Foot - 0.5f) * scale));
        }

        /// <summary>The coins as a reward: the heap that fits the amount, "+N".</summary>
        internal static Item CoinsItem(IPainter p, int coins)
        {
            (float head, float foot) = Seen(p, ShopBodyDesign.CoinPack(OfferStyleLook.CoinPicture(coins)));
            return new Item((pp, box) => Coins(pp, box, coins), PlaytestText.F("bloompass.plus", NumberText.Group(coins)), head, foot);
        }

        /// <summary>A booster's charges as a reward: its icon, "×N" (Extra Slot's picture lies low in its square, the others fill theirs).</summary>
        internal static Item BoosterItem(string booster, int count)
        {
            float clear = booster == "extra_slot" ? 0.18f : 0.02f;
            return new Item((p, box) => Kit.BoosterIcon(p, booster, box), PlaytestText.F("offer.times", NumberText.Group(count)), clear, 1f - clear);
        }

        /// <summary>Each booster of a grant with charges, as rewards.</summary>
        internal static IEnumerable<Item> BoosterItems(BoosterGrant grant)
        {
            foreach ((string id, int count) in new[] { ("extra_slot", grant.ExtraSlot), ("shuffle", grant.Shuffle), ("return", grant.Return), ("bloom_burst", grant.BloomBurst) })
            {
                if (count > 0)
                {
                    yield return BoosterItem(id, count);
                }
            }
        }

        /// <summary>A profile frame as a reward: the owner's picture of it, its middle open.</summary>
        internal static Item FrameReward(string id)
        {
            const string kind = "frame.";
            string? picture = ProfileFrameMotion.Of(id.StartsWith(kind, StringComparison.Ordinal) ? id.Substring(kind.Length) : id)?.Picture;
            string? name = picture == null ? null : PainterBase.DecorPrefix + picture;
            return new Item((p, box) =>
            {
                if (name != null)
                {
                    Kit.OwnerPicture(p, name, box);
                }
            }, string.Empty, 0f, 1f);
        }

        /// <summary>A profile avatar as a reward: its picture in its ring.</summary>
        internal static Item AvatarReward(AvatarItem avatar) => new Item((p, box) => Kit.AvatarPicture(p, box.Scale(0.9f, 0.9f), avatar, ring: true), string.Empty, 0.05f, 0.95f);

        /// <summary>One avatar of several, the player's choice: two of them, one over the other's corner, with "1 of 2" (<see cref="MakeoverLook.AvatarPair"/>).</summary>
        internal static Item AvatarChoice(AvatarItem first, AvatarItem second, string count) => new Item((p, box) =>
        {
            (Box back, Box front) = MakeoverLook.AvatarPair(box.Scale(0.98f, 0.98f));
            Kit.AvatarPicture(p, back, first, ring: true);
            Kit.AvatarPicture(p, front, second, ring: true);
        }, count, 0.01f, 0.99f);

        /// <summary>Where a picture trimmed to its figure shows in a square box it is fitted into: its top and bottom as shares of the box.</summary>
        private static (float Head, float Foot) Seen(IPainter p, string picture)
        {
            float half = p.SpriteSize(picture) is (int Width, int Height) size && size.Width > 0 ? Math.Min(1f, size.Height / (float)size.Width) / 2f : 0.42f;
            return (0.5f - half, 0.5f + half);
        }

        /// <summary>
        /// A chest as a reward (the owner's word of 2026-12-25: "a chest must be shown", not what it holds): the game's own chest, shut, with no
        /// count; what it holds is on its tooltip (<see cref="RewardTips"/>).
        /// </summary>
        internal static Item ChestItem(ChestRig rig)
        {
            (float head, float foot) = ChestOpening.RestSpan(rig);
            return new Item((p, box) => Chest(p, rig, box), string.Empty, head, foot) { Rig = rig };
        }

        private static void Chest(IPainter p, ChestRig rig, Box box)
        {
            p.Mark("ui.minigame.chest");
            ChestOpeningView.Rest(p, rig, box);
        }

        /// <summary>How tall a chest alone on its card is, a share of the card's height.</summary>
        private const float ChestShare = 0.74f;

        /// <summary>A card's rewards, each with its count lying a little over its foot; a chest alone big in the card's middle.</summary>
        internal static void Rewards(IPainter p, Box row, IReadOnlyList<Item> rewards)
        {
            if (rewards.Count == 0)
            {
                return;
            }

            if (rewards.Count == 1 && rewards[0].Rig is { } chest)
            {
                Chest(p, chest, ChestOpening.RestIn(chest, row, ChestShare));
                return;
            }

            IReadOnlyList<(Box Icon, Box Count)> slots = BloomRewardsLook.Settle(row, BloomRewardsLook.Row(row, rewards.Count).Slots, rewards.Select(i => (i.Head, i.Foot)).ToArray());
            for (int i = 0; i < rewards.Count; i++)
            {
                rewards[i].Draw(p, slots[i].Icon);
                if (rewards[i].Count.Length > 0)
                {
                    Count(p, rewards[i].Count, slots[i].Count);
                }
            }
        }

        /// <summary>
        /// The stopwatch at the top right corner of a reward that lasts some minutes (<paramref name="box"/> its icon), as big beside a small icon as
        /// it needs to be seen. Its picture is made at one size and scaled, so a page can make it ahead (<see cref="Warm"/>) and an icon that
        /// breathes or grows asks for no new one.
        /// </summary>
        public static void Stopwatch(IPainter p, Box box)
        {
            float w = box.Width * 0.46f;
            p.PushTransform(box.Right - (w * 0.32f), box.Top + (w * 0.36f), w / StopwatchMade, 0f, 0f);
            // A dark rim under it, so its gold stands off the coin's.
            p.FillCircle(0f, StopwatchMade * 0.07f, StopwatchMade * 0.45f, C.InkBrown);
            StopwatchFace(p);
            p.PopTransform();
        }

        /// <summary>The size its picture is made at: between a small icon's on a bar and the big ones over an opened chest.</summary>
        private const float StopwatchMade = 96f;

        private static void StopwatchFace(IPainter p) =>
            p.Picture("ui.offer.stopwatch", Box.FromCenter(0f, 0f, StopwatchMade, StopwatchMade), (pw, ph) => UiRaster.Stopwatch(Math.Max(pw, ph), C.MedalGold, C.CreamFace, C.InkBrown));

        /// <summary>
        /// Asks ahead for the stopwatch where a stage of <paramref name="bar"/> gives a Coin Rush (<see cref="SlingshotPhysicsCheckpoints.Timed"/>), so
        /// the first one to come on the bar, in a passage or out of a chest never holds the page: every frame, as idle work it does not wait for.
        /// </summary>
        public static void Warm(IPainter p, SlingshotPhysicsCheckpoints bar)
        {
            if (bar.Timed && p is IPictureWarmer warmer && warmer.WarmsPictures)
            {
                s_warmed = p;
                warmer.Warm(s_warm);
            }
        }

        private static IPainter? s_warmed;

        private static readonly Action s_warm = () => StopwatchFace(s_warmed!);

        /// <summary>
        /// A node on the track: the owner's chip of its state with <paramref name="text"/> on it (white in the dark outline, brown
        /// on the cream one; none when <paramref name="label"/> is false), its height <paramref name="share"/> of the circle's.
        /// </summary>
        public static void Node(IPainter p, Box node, string text, BloomRowState state, float share, bool label = true)
        {
            string picture = s_chips[(int)state];
            float circle = node.Width * BloomPassLook.ChipCircleShare;
            if (p.HasSprite(picture))
            {
                p.Sprite(picture, node);
            }
            else
            {
                p.FillCircle(node.CenterX, node.CenterY, circle / 2f, state == BloomRowState.Later ? C.CreamFace : state == BloomRowState.Current ? C.MedalGold : C.BloomRewardsTrack);
            }

            if (!label)
            {
                return;
            }

            p.Mark("font.shop");
            TextLook look = state == BloomRowState.Later ? TextLook.Plain(C.InkBrown) : NavigationSkin.TitleLetters;
            p.Text(text, node.CenterX, node.CenterY, NavigationSkin.Balance, look.FillTop, circle * 0.78f, circle * share / p.U(NavigationSkin.Balance.Size), look);
        }

        /// <summary>The time left on the cream pill with the stopwatch (other words without it).</summary>
        public static void Timer(IPainter p, Box pill, string left, bool stopwatch = true)
        {
            p.FillRound(pill.Offset(0f, pill.Height * 0.08f), pill.Height / 2f, C.GardenShadow.WithAlpha(0.25f));
            Box content = Kit.HasSkin(p, SkinSlices.PillCream) ? Kit.Skin(p, SkinSlices.PillCream, pill) : pill;
            if (!Kit.HasSkin(p, SkinSlices.PillCream))
            {
                p.FillRound(pill, pill.Height / 2f, C.CreamFace);
            }

            float icon = pill.Height * 0.74f;
            Box watch = Box.FromCenter(pill.Left + (pill.Height * 0.62f), pill.CenterY, icon, icon);
            if (stopwatch)
            {
                p.Picture("ui.offer.stopwatch", watch, (w, h) => UiRaster.Stopwatch(Math.Max(w, h), C.MedalGold, C.CreamFace, C.InkBrown));
            }

            Box text = stopwatch ? new Box(watch.Right + (pill.Height * 0.1f), content.Top, content.Right, content.Bottom) : content;
            p.Mark("font.shop");
            p.Text(left, text.CenterX, pill.CenterY, NavigationSkin.Balance, C.InkBrown, text.Width * 0.94f,
                pill.Height * 0.48f / p.U(NavigationSkin.Balance.Size), TextLook.Plain(C.InkBrown));
        }

        /// <summary>A reward popup's cream card, every popup's own (<see cref="Kit.PopupFrame"/>).</summary>
        public static void Panel(IPainter p, Box card)
        {
            p.Mark("ui.bloomrewards.card");
            Kit.PopupFrame(p, card);
        }

        private static readonly string s_cream = PainterBase.DecorPrefix + OwnerPictures.RewardCard(false), s_claimed = PainterBase.DecorPrefix + OwnerPictures.RewardCard(true);

        private static readonly string[] s_wells = Array.ConvertAll(new[] { RewardTheme.Leaf, RewardTheme.Sand }, t => PainterBase.DecorPrefix + OwnerPictures.RewardWell(t));

        /// <summary>
        /// A reward popup's well (<see cref="BloomRewardsRegions"/>, the rows running up): the theme's well with round corners, the
        /// track with its lime fill climbing over the reached nodes and as far toward the next one as is done (<paramref name="part"/>), each card
        /// cream with its rewards (<paramref name="content"/>) and the padlock over its corner until it is reached, the current one's too (the
        /// owner's word of 2026-12-25), swaying when its card is tapped, a reached one light green with only the check in its middle, and the nodes (a reached one
        /// popping as the fill passes, the current one bigger, swelling once with its card as the fill gets there, then still). The sparkles, the gold cards and the
        /// divider are the pass' alone (the owner's word of 2026-12-22). Every card is a little smaller under the finger, and a tap opens its
        /// tooltip (<paramref name="tip"/>; the owner's word of 2026-12-25), which <see cref="Tip"/> draws over the popup.
        /// </summary>
        /// <param name="reached">How many rows from the bottom are reached (the next one is the current one).</param>
        /// <param name="part">How much of the way to the next row is done (0 to 1), as the game's bar has it.</param>
        /// <param name="number">A row's node's text.</param>
        /// <param name="content">Draws a row's rewards on its card as drawn.</param>
        public static void Road(IPainter p, BloomRewardsRegions r, RewardTheme theme, int reached, float part, float since, Func<int, string> number, Action<int, Box> content, RewardTip tip, DesignApp app)
        {
            float radius = BloomRewardsLook.WellRadius * r.K;
            (Rgba well, Rgba track) = theme == RewardTheme.Sand ? (C.RewardsSandWell, C.RewardsSandTrack) : (C.BloomRewardsWell, C.BloomRewardsTrackPale);
            string picture = s_wells[(int)theme];
            p.Mark("ui.bloomrewards.well");
            p.PushClipRound(r.Well, radius);
            // The well covers the box (its middle kept, cut by the round corners), its colour under it at the edges.
            p.FillRound(r.Well, radius, well);
            if (p.SpriteSize(picture) is (int Width, int Height) size)
            {
                float cover = Math.Max(r.Well.Width / size.Width, r.Well.Height / size.Height);
                p.Sprite(picture, Box.FromCenter(r.Well.CenterX, r.Well.CenterY, size.Width * cover, size.Height * cover));
            }

            p.Mark("ui.bloomrewards.track");
            p.FillRound(r.Track, r.Track.Width / 2f, track);
            if (BloomRewardsLook.Fill(r, reached, part, since) is Box fill)
            {
                p.FillRound(fill, fill.Width / 2f, C.BloomRewardsTrack);
            }

            int count = r.Rows.Count;
            float swell = BloomRewardsLook.Arrive(since);
            tip.Padlocks.Clear();
            for (int i = 0; i < count; i++)
            {
                if (r.Rows[i].Bottom < r.View.Top || r.Rows[i].Top > r.View.Bottom)
                {
                    continue;
                }

                float grown = (i == reached ? swell : 1f) * (app.DrawingCovered ? 1f : Touched(p, app, tip, i, r.Rows[i], r.View, since));
                Box row = r.Rows[i].Scale(grown, grown);
                p.Mark("ui.bloomrewards.row");
                Face(p, row, i < reached ? s_claimed : s_cream, false, -1f);
                BloomRowParts parts = BloomRewardsLook.Row(row, 0);
                if (i < reached)
                {
                    // The rewards taken: only the check, big in the middle (the owner's word of 2026-12-21; the pass keeps its rewards).
                    Kit.CheckBadge(p, parts.Check.CenterX, parts.Check.CenterY, parts.Check.Width);
                    continue;
                }

                content(i, row);
                Lock(p, tip, i, parts.Padlock, app.Now);
            }

            for (int i = 0; i < count; i++)
            {
                if (r.Nodes[i].Bottom < r.View.Top || r.Nodes[i].Top > r.View.Bottom)
                {
                    continue;
                }

                BloomRowState state = i < reached ? BloomRowState.Claimed : i == reached ? BloomRowState.Current : BloomRowState.Later;
                float scale = state switch
                {
                    BloomRowState.Claimed => BloomRewardsLook.NodePop(since - BloomRewardsLook.PassedAt(r, i, reached, part)),
                    BloomRowState.Current => BloomRewardsLook.CurrentNodeScale * swell,
                    _ => 1f,
                };
                p.Mark("ui.bloomrewards.node");
                string text = number(i);
                Node(p, r.Nodes[i].Scale(scale, scale), text, state, text.Length > 3 ? 0.34f : 0.44f);
            }

            p.PopClip();
        }

        /// <summary>
        /// The road's open tooltip over the popup: what card <c>i</c> says (<paramref name="said"/>), or for a card with a chest that is not taken yet
        /// what the chest holds (<paramref name="chest"/>, null for the others).
        /// </summary>
        public static void Tip(IPainter p, BloomRewardsRegions r, RewardTip tip, DesignApp app, Func<int, string> said, Func<int, IReadOnlyList<Item>?> chest)
        {
            float margin = p.U(14f);
            Tip(p, tip, app.Now, i => r.Rows[i], new Box(r.Card.Left + margin, r.Well.Top, r.Card.Right - margin, r.Card.Bottom - margin), new Box(r.Card.Left, r.View.Top, r.Card.Right, r.View.Bottom), said, chest);
        }

        // ------------------------------------------------------------ a card's press, padlock and tooltip, shared by every popup and page with reward cards

        /// <summary>
        /// Makes reward card <paramref name="index"/> at <paramref name="card"/> take the finger where it shows in <paramref name="view"/>: a tap opens
        /// (or closes) its tooltip with a click. Returns its size under the finger. A <paramref name="button"/> of its own at its foot (the pass'
        /// Claim) presses alone.
        /// </summary>
        internal static float Touched(IPainter p, DesignApp app, RewardTip tip, int index, Box card, Box view, float since, Box? button = null)
        {
            if (button is Box foot)
            {
                // The card takes the finger down to its button.
                card = new Box(card.Left, card.Top, card.Right, Math.Min(card.Bottom, Kit.Touch(p, foot).Top));
            }

            if (!(RewardTips.Touch(p, card, view, tip) is Box touch))
            {
                return 1f;
            }

            p.Hit(touch, () =>
            {
                tip.Tap(index, app.Now);
                app.Sound.Play(SoundCue.Click);
            });
            return RewardTips.Press(p, touch, since, tip, app.Now);
        }

        /// <summary>Card <paramref name="index"/>'s padlock: in its place, or kept for <see cref="Tip(IPainter, RewardTip, float, Func{int, Box}, Box, Box, Func{int, string}, Func{int, IReadOnlyList{Item}?})"/> to draw over everything while it sways or its tooltip is open.</summary>
        internal static void Lock(IPainter p, RewardTip tip, int index, Box padlock, float now)
        {
            if (tip.Sway(index, now) is (float turn, float scale))
            {
                tip.Padlocks.Add((padlock, turn, scale));
            }
            else
            {
                Padlock(p, padlock);
            }
        }

        /// <summary>
        /// The open tooltip over cards laid out by <paramref name="card"/>, inside <paramref name="room"/>: what card <c>i</c> says, or what its chest
        /// holds; then the tapped card's padlock over the bubble's edge, inside <paramref name="view"/>.
        /// </summary>
        internal static void Tip(IPainter p, RewardTip tip, float now, Func<int, Box> card, Box room, Box view, Func<int, string> said, Func<int, IReadOnlyList<Item>?> chest)
        {
            RewardTips.Draw(p, tip, now,
                i => chest(i) is { } held ? RewardTipLook.Rewards(card(i), room, p.U(1f), held.Count) : RewardTips.Words(p, said(i), card(i), room),
                (i, t) =>
                {
                    if (chest(i) is { } held)
                    {
                        RewardTips.RewardsOn(p, held, t);
                    }
                    else
                    {
                        RewardTips.WordsOn(p, said(i), t);
                    }
                });
            if (tip.Padlocks.Count > 0)
            {
                p.PushClip(view);
                foreach ((Box padlock, float turn, float scale) in tip.Padlocks)
                {
                    Padlock(p, padlock, turn, scale);
                }

                p.PopClip();
            }
        }
    }
}
