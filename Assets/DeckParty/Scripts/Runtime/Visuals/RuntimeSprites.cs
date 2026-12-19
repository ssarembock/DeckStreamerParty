using System;
using UnityEngine;

namespace DeckParty
{
    /// <summary>Procedurally generated shapes used by placeholders and effects before real art is assigned.</summary>
    public static class RuntimeSprites
    {
        static Sprite s_Circle;
        static Sprite s_Glow;
        static Sprite s_Rounded;
        static Sprite s_Square;

        public static Sprite Circle => s_Circle != null ? s_Circle : (s_Circle = Build("dp_circle", 128, Vector4.zero, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            return Mathf.Clamp01((1f - d) * 64f);
        }));

        public static Sprite Glow => s_Glow != null ? s_Glow : (s_Glow = Build("dp_glow", 128, Vector4.zero, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            float a = Mathf.Clamp01(1f - d);
            return a * a;
        }));

        public static Sprite Rounded => s_Rounded != null ? s_Rounded : (s_Rounded = Build("dp_rounded", 64, new Vector4(20, 20, 20, 20), (x, y) =>
        {
            // Rounded box SDF in a -1..1 space with corner radius 0.55.
            const float r = 0.55f;
            float qx = Mathf.Abs(x) - (1f - r);
            float qy = Mathf.Abs(y) - (1f - r);
            float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
            return Mathf.Clamp01(-outside * 32f);
        }));

        public static Sprite Square => s_Square != null ? s_Square : (s_Square = Build("dp_square", 8, Vector4.zero, (x, y) => 1f));

        static Sprite s_RoundedFrame;

        /// <summary>
        /// A rounded rectangle outline (9-sliced, 64 px with 22 px borders): the gamepad selector's frame until UI Skin >
        /// Controller selector frame has art.
        /// </summary>
        public static Sprite RoundedFrame => s_RoundedFrame != null ? s_RoundedFrame : (s_RoundedFrame = Build("dp_rounded_frame", 64, new Vector4(22, 22, 22, 22), (x, y) =>
        {
            const float r = 0.6f;
            const float thickness = 0.2f;
            float qx = Mathf.Abs(x) - (1f - r);
            float qy = Mathf.Abs(y) - (1f - r);
            float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
            // Inside the shape and within the line's thickness of its edge.
            float edge = Mathf.Clamp01(-outside * 32f);
            float inner = Mathf.Clamp01((-outside - thickness) * 32f);
            return edge - inner;
        }));

        static Sprite s_Vignette;

        /// <summary>Transparent centre fading to opaque edges (the danger vignette).</summary>
        public static Sprite Vignette => s_Vignette != null ? s_Vignette : (s_Vignette = Build("dp_vignette", 128, Vector4.zero, (x, y) =>
        {
            float edge = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
            float t = Mathf.Clamp01((edge - 0.55f) / 0.45f);
            return t * t;
        }));

        static Sprite s_Arrow;

        /// <summary>A soft horizontal bar with a pointed right end (targeting arrows and link lines).</summary>
        public static Sprite Arrow => s_Arrow != null ? s_Arrow : (s_Arrow = Build("dp_arrow", 64, Vector4.zero, (x, y) =>
        {
            float body = Mathf.Clamp01((0.35f - Mathf.Abs(y)) * 12f);
            float head = x > 0.4f ? Mathf.Clamp01(((1f - x) * 1.6f - Mathf.Abs(y)) * 12f) : body;
            return Mathf.Max(body * (x <= 0.4f ? 1f : 0f), head);
        }));

        static Sprite s_Rays;

        /// <summary>A soft sunburst (12 tapering rays from a bright core): the "maxed" shine behind community icons.</summary>
        public static Sprite Rays => s_Rays != null ? s_Rays : (s_Rays = Build("dp_rays", 128, Vector4.zero, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            if (d >= 1f) return 0f;
            float angle = Mathf.Atan2(y, x);
            float ray = Mathf.Pow(Mathf.Abs(Mathf.Cos(angle * 6f)), 8f);
            float fade = Mathf.Clamp01(1f - d);
            float core = Mathf.Clamp01(1f - d * 2.2f);
            return Mathf.Max(ray * fade * fade * 1.4f, core * core);
        }));

        static Sprite s_TailDown;

        /// <summary>A soft triangle pointing down (the chat bubble's tail until real art is assigned).</summary>
        public static Sprite TailDown => s_TailDown != null ? s_TailDown : (s_TailDown = Build("dp_tail_down", 64, Vector4.zero, (x, y) =>
        {
            // Wide at the top (y = 1), a point at the bottom (y = -1).
            float half = (y + 1f) * 0.5f * 0.92f;
            return Mathf.Clamp01((half - Mathf.Abs(x)) * 24f) * Mathf.Clamp01((y + 0.98f) * 24f);
        }));

        static Sprite s_DottedRing;

        /// <summary>
        /// A dotted ring (16 rounded dashes) the size of the avatar ring: the Hype Men's spare seats in chat. 256 px, so it
        /// stays crisp on the big chat avatars.
        /// </summary>
        public static Sprite DottedRing => s_DottedRing != null ? s_DottedRing : (s_DottedRing = Build("dp_dotted_ring", 256, Vector4.zero, (x, y) =>
        {
            const int dashes = 16;
            const float radius = 58f / 64f;       // the same circle as the avatar ring placeholder (ui_ring)
            const float halfWidth = 5.5f / 64f;   // a little bolder than the solid ring, so the gaps read
            float d = Mathf.Sqrt(x * x + y * y);
            float ring = Mathf.Clamp01((halfWidth - Mathf.Abs(d - radius)) * 128f);
            if (ring <= 0f) return 0f;
            // Position along the ring in dash units; each dash fills 55% of its unit, with soft ends.
            float along = (Mathf.Atan2(y, x) / (2f * Mathf.PI) + 1f) * dashes;
            float t = along - Mathf.Floor(along);
            float dash = Mathf.Clamp01((0.275f - Mathf.Abs(t - 0.5f)) * 40f);
            return ring * dash;
        }));

        static Sprite s_Funnel;
        static readonly Vector2[] s_FunnelOutline =
        {
            new Vector2(-54, 46), new Vector2(54, 46), new Vector2(12, -4), new Vector2(12, -50), new Vector2(-12, -38), new Vector2(-12, -4),
        };

        /// <summary>
        /// A funnel: the shop filter's icon while the UI Skin's Shop Filter slot has no art (the same shape as the generated
        /// icon_filter placeholder).
        /// </summary>
        public static Sprite Funnel => s_Funnel != null ? s_Funnel : (s_Funnel = Build("dp_funnel", 128, Vector4.zero, (x, y) =>
            Mathf.Clamp01(0.5f - (SdPolygon(new Vector2(x, y) * 64f, s_FunnelOutline) - 3f))));

        static Sprite s_Chevron;

        /// <summary>A small right-pointing chevron (the shop filter button's "opens to the right" cue).</summary>
        public static Sprite Chevron => s_Chevron != null ? s_Chevron : (s_Chevron = Build("dp_chevron", 64, Vector4.zero, (x, y) =>
        {
            var p = new Vector2(x, y) * 32f;
            float a = Segment(p, new Vector2(-8, 16), new Vector2(8, 0));
            float b = Segment(p, new Vector2(8, 0), new Vector2(-8, -16));
            return Mathf.Clamp01(0.5f - (Mathf.Min(a, b) - 4.5f));
        }));

        static Sprite s_BoldArrow;

        static readonly Vector2[] s_BoldArrowOutline =
        {
            new Vector2(-42, 12), new Vector2(4, 12), new Vector2(4, 34), new Vector2(44, 0), new Vector2(4, -34), new Vector2(4, -12), new Vector2(-42, -12),
        };

        /// <summary>
        /// A bold right-pointing arrow (2026-12-19: the Puzzles map's icons that lead to the next and previous area; turned
        /// round for the way back).
        /// </summary>
        public static Sprite BoldArrow => s_BoldArrow != null ? s_BoldArrow : (s_BoldArrow = Build("dp_bold_arrow", 128, Vector4.zero, (x, y) =>
            Mathf.Clamp01(0.5f - (SdPolygon(new Vector2(x, y) * 64f, s_BoldArrowOutline) - 4f))));

        static Sprite s_SortBars;

        /// <summary>
        /// Three rounded bars, longest on top (2026-12-08: the How to Play price sorter; flip it upside down for low to high).
        /// </summary>
        public static Sprite SortBars => s_SortBars != null ? s_SortBars : (s_SortBars = Build("dp_sort_bars", 64, Vector4.zero, (x, y) =>
        {
            var p = new Vector2(x, y) * 32f;
            float a = Segment(p, new Vector2(-21, 15), new Vector2(21, 15));
            float b = Segment(p, new Vector2(-21, 0), new Vector2(7, 0));
            float c = Segment(p, new Vector2(-21, -15), new Vector2(-7, -15));
            return Mathf.Clamp01(0.5f - (Mathf.Min(a, Mathf.Min(b, c)) - 4.5f));
        }));

        static Sprite s_Tick;

        /// <summary>A bold tick (the Custom Set pop-up's "picked" badge while the UI Skin has no picture for it).</summary>
        public static Sprite Tick => s_Tick != null ? s_Tick : (s_Tick = Build("dp_tick", 64, Vector4.zero, (x, y) =>
        {
            var p = new Vector2(x, y) * 32f;
            float a = Segment(p, new Vector2(-15, 1), new Vector2(-5, -10));
            float b = Segment(p, new Vector2(-5, -10), new Vector2(16, 12));
            return Mathf.Clamp01(0.5f - (Mathf.Min(a, b) - 4.5f));
        }));

        // ------------------------------------------------------------------ 2026-12-05: Puzzles map, tutorial, Players panel alerts

        static Sprite s_Star;
        static Vector2[] s_StarOutline;

        /// <summary>A five-pointed star with softly rounded points (puzzle level stars).</summary>
        public static Sprite Star => s_Star != null ? s_Star : (s_Star = Build("dp_star", 128, Vector4.zero, (x, y) =>
        {
            if (s_StarOutline == null)
            {
                s_StarOutline = new Vector2[10];
                for (int i = 0; i < 10; i++)
                {
                    float angle = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
                    float radius = i % 2 == 0 ? 60f : 26f;
                    s_StarOutline[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                }
            }
            var p = new Vector2(x, y - 0.06f) * 64f;
            return Mathf.Clamp01(0.5f - (SdPolygon(p, s_StarOutline) - 2.5f));
        }));

        static Sprite s_Ring;

        /// <summary>A round ring (node rings, the tutorial's pointer ring around round targets).</summary>
        public static Sprite Ring => s_Ring != null ? s_Ring : (s_Ring = Build("dp_ring", 256, Vector4.zero, (x, y) =>
        {
            float d = Mathf.Sqrt(x * x + y * y);
            return Mathf.Clamp01((0.07f - Mathf.Abs(d - 0.9f)) * 128f);
        }));

        static Sprite s_Padlock;

        /// <summary>A padlock: shackle on a rounded body with a keyhole (locked puzzle levels).</summary>
        public static Sprite Padlock => s_Padlock != null ? s_Padlock : (s_Padlock = Build("dp_padlock", 128, Vector4.zero, (x, y) =>
        {
            var p = new Vector2(x, y) * 64f;
            // Body: a rounded box in the lower part.
            var q = new Vector2(Mathf.Abs(p.x) - 30f, Mathf.Abs(p.y + 16f) - 24f);
            float body = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - 8f;
            // Shackle: a half ring above the body, its legs running down into it.
            var c = p - new Vector2(0f, 10f);
            float arc = c.y >= 0f ? Mathf.Abs(c.magnitude - 20f) - 6f : 99f;
            float legs = Mathf.Max(Mathf.Abs(Mathf.Abs(p.x) - 20f) - 6f, Mathf.Abs(p.y - 2f) - 8f);
            float shape = Mathf.Min(body, Mathf.Min(arc, legs));
            // Keyhole cut out of the body.
            float hole = Mathf.Min((p - new Vector2(0f, -10f)).magnitude - 7f, Mathf.Max(Mathf.Abs(p.x) - 3.5f, Mathf.Abs(p.y + 22f) - 10f));
            shape = Mathf.Max(shape, -hole);
            return Mathf.Clamp01(0.5f - shape);
        }));

        static Sprite s_Plug;

        /// <summary>An unplugged plug with a spark gap (Server Down badges while the UI Skin has no art).</summary>
        public static Sprite Plug => s_Plug != null ? s_Plug : (s_Plug = Build("dp_plug", 128, Vector4.zero, (x, y) =>
        {
            var p = new Vector2(x, y) * 64f;
            // The plug's head: a rounded box with two prongs, and its cable going down-left.
            var q = new Vector2(Mathf.Abs(p.x - 12f) - 16f, Mathf.Abs(p.y - 8f) - 14f);
            float head = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - 6f;
            float prongA = Mathf.Max(Mathf.Abs(p.x - 4f) - 3.5f, Mathf.Abs(p.y - 34f) - 9f);
            float prongB = Mathf.Max(Mathf.Abs(p.x - 20f) - 3.5f, Mathf.Abs(p.y - 34f) - 9f);
            float cable = Segment(p, new Vector2(12f, -12f), new Vector2(-8f, -44f)) - 5f;
            float spark1 = Segment(p, new Vector2(-30f, 30f), new Vector2(-18f, 22f)) - 3.5f;
            float spark2 = Segment(p, new Vector2(-38f, 8f), new Vector2(-24f, 8f)) - 3.5f;
            float spark3 = Segment(p, new Vector2(-14f, 48f), new Vector2(-10f, 36f)) - 3.5f;
            float shape = Mathf.Min(Mathf.Min(Mathf.Min(head, prongA), Mathf.Min(prongB, cable)), Mathf.Min(spark1, Mathf.Min(spark2, spark3)));
            return Mathf.Clamp01(0.5f - shape);
        }));

        static Sprite s_Mortarboard;
        static readonly Vector2[] s_BoardOutline = { new Vector2(-54, 18), new Vector2(0, 40), new Vector2(54, 18), new Vector2(0, -4) };

        /// <summary>A graduation cap (the tutorial's node on the Puzzles map).</summary>
        public static Sprite Mortarboard => s_Mortarboard != null ? s_Mortarboard : (s_Mortarboard = Build("dp_mortarboard", 128, Vector4.zero, (x, y) =>
        {
            var p = new Vector2(x, y) * 64f;
            float board = SdPolygon(p, s_BoardOutline) - 2f;
            var q = new Vector2(Mathf.Abs(p.x) - 26f, Mathf.Abs(p.y + 16f) - 14f);
            float cap = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - 5f;
            float tassel = Segment(p, new Vector2(40f, 14f), new Vector2(42f, -26f)) - 3f;
            float knot = (p - new Vector2(42f, -30f)).magnitude - 6f;
            return Mathf.Clamp01(0.5f - Mathf.Min(Mathf.Min(board, cap), Mathf.Min(tassel, knot)));
        }));

        static Sprite s_Flame;
        static Vector2[] s_FlameOutline;

        /// <summary>
        /// A flame with a hollow inner tongue (2026-12-09: the Random Mix win streak on the Puzzles map, while UI Skin > Puzzles
        /// map > Streak icon is empty). A teardrop whose tip leans a little to the right.
        /// </summary>
        public static Sprite Flame => s_Flame != null ? s_Flame : (s_Flame = Build("dp_flame", 128, Vector4.zero, (x, y) =>
        {
            if (s_FlameOutline == null)
            {
                const int points = 56;
                s_FlameOutline = new Vector2[points];
                for (int i = 0; i < points; i++)
                {
                    float t = i * Mathf.PI * 2f / points;
                    float up = Mathf.Cos(t);
                    // A teardrop: round at the bottom, pointed at the top (t = 0), its tip bent to the right.
                    float side = Mathf.Sin(t) * Mathf.Pow(Mathf.Abs(Mathf.Sin(t * 0.5f)), 1.5f);
                    float lean = 12f * Mathf.Pow((up + 1f) * 0.5f, 3f);
                    s_FlameOutline[i] = new Vector2(side * 52f + lean, up * 58f - 4f);
                }
            }
            var p = new Vector2(x, y) * 64f;
            float outer = SdPolygon(p, s_FlameOutline) - 1.5f;
            // The inner tongue, a smaller flame low in the middle, cut out of the outer one.
            const float scale = 0.42f;
            var inner = (p - new Vector2(-2f, -26f)) / scale;
            float hole = SdPolygon(inner, s_FlameOutline) * scale + 1f;
            return Mathf.Clamp01(0.5f - Mathf.Max(outer, -hole));
        }));

        static Sprite s_Pencil;

        /// <summary>A pencil lying at 45 degrees, in a -64..64 space before the tilt.</summary>
        static readonly Vector2[] s_PencilOutline =
        {
            new Vector2(-50, -11), new Vector2(26, -11), new Vector2(52, 0), new Vector2(26, 11), new Vector2(-50, 11),
        };

        /// <summary>A pencil (the Puzzles map's Custom Game node while the UI Skin has no picture for it; 2026-12-18).</summary>
        public static Sprite Pencil => s_Pencil != null ? s_Pencil : (s_Pencil = Build("dp_pencil", 128, Vector4.zero, (x, y) =>
        {
            // Turned back 45 degrees, so the pencil points to the top right.
            var p = new Vector2(x, y) * 64f;
            const float c = 0.70710678f;
            var turned = new Vector2(p.x * c + p.y * c, -p.x * c + p.y * c);
            // A band across the body near the back end (the ferrule) is left empty.
            float body = SdPolygon(turned, s_PencilOutline) - 2f;
            float ferrule = Mathf.Abs(turned.x + 30f) - 2.5f;
            return Mathf.Clamp01(0.5f - Mathf.Max(body, -ferrule));
        }));

        static Sprite s_Trophy;
        static readonly Vector2[] s_CupOutline =
        {
            new Vector2(-34, 48), new Vector2(34, 48), new Vector2(28, 10), new Vector2(14, -6), new Vector2(-14, -6), new Vector2(-28, 10),
        };

        /// <summary>A trophy cup with handles, stem and base (achievements with no icon in the UI Skin; 2026-12-18).</summary>
        public static Sprite Trophy => s_Trophy != null ? s_Trophy : (s_Trophy = Build("dp_trophy", 128, Vector4.zero, (x, y) =>
        {
            var p = new Vector2(x, y) * 64f;
            float cup = SdPolygon(p, s_CupOutline) - 3f;
            // Handles: the outer halves of two rings beside the cup.
            var h = new Vector2(Mathf.Abs(p.x) - 32f, p.y - 28f);
            float handle = h.x > 0f ? Mathf.Abs(h.magnitude - 14f) - 4.5f : 99f;
            float stem = Mathf.Max(Mathf.Abs(p.x) - 6f, Mathf.Abs(p.y + 20f) - 14f);
            var q = new Vector2(Mathf.Abs(p.x) - 22f, Mathf.Abs(p.y + 42f) - 5f);
            float foot = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - 4f;
            return Mathf.Clamp01(0.5f - Mathf.Min(Mathf.Min(cup, handle), Mathf.Min(stem, foot)));
        }));

        static Sprite s_Question;

        /// <summary>A question mark (secret achievements; 2026-12-18).</summary>
        public static Sprite Question => s_Question != null ? s_Question : (s_Question = Build("dp_question", 128, Vector4.zero, (x, y) =>
        {
            var p = new Vector2(x, y) * 64f;
            // The hook: an arc from the upper left, over the top and down the right to the bottom of its circle.
            var c = p - new Vector2(0f, 22f);
            float angle = Mathf.Atan2(c.y, c.x) * Mathf.Rad2Deg;
            float arc = angle >= -90f && angle <= 160f ? Mathf.Abs(c.magnitude - 20f) - 7f : 99f;
            float capA = (p - (new Vector2(Mathf.Cos(160f * Mathf.Deg2Rad), Mathf.Sin(160f * Mathf.Deg2Rad)) * 20f + new Vector2(0f, 22f))).magnitude - 7f;
            float stem = Segment(p, new Vector2(0f, 2f), new Vector2(0f, -14f)) - 7f;
            float dot = (p - new Vector2(0f, -38f)).magnitude - 8.5f;
            return Mathf.Clamp01(0.5f - Mathf.Min(Mathf.Min(arc, capA), Mathf.Min(stem, dot)));
        }));

        /// <summary>Signed distance to a simple polygon (any winding, convex or not), in the polygon's units.</summary>
        static float SdPolygon(Vector2 p, Vector2[] v)
        {
            float d = Vector2.Dot(p - v[0], p - v[0]);
            float s = 1f;
            for (int i = 0, j = v.Length - 1; i < v.Length; j = i, i++)
            {
                var e = v[j] - v[i];
                var w = p - v[i];
                var b = w - e * Mathf.Clamp01(Vector2.Dot(w, e) / Vector2.Dot(e, e));
                d = Mathf.Min(d, Vector2.Dot(b, b));
                bool c1 = p.y >= v[i].y;
                bool c2 = p.y < v[j].y;
                bool c3 = e.x * w.y > e.y * w.x;
                if ((c1 && c2 && c3) || (!c1 && !c2 && !c3)) s = -s;
            }
            return s * Mathf.Sqrt(d);
        }

        static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            var pa = p - a;
            var ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude;
        }

        static Sprite Build(string name, int size, Vector4 border, Func<float, float, float> alpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };

            var pixels = new Color32[size * size];
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float x = (px + 0.5f) / size * 2f - 1f;
                    float y = (py + 0.5f) / size * 2f - 1f;
                    byte a = (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha(x, y)) * 255f);
                    pixels[py * size + px] = new Color32(255, 255, 255, a);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);

            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
            sprite.name = name;
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        /// <summary>Vertical two-colour gradient texture for backgrounds.</summary>
        public static Texture2D Gradient(Color top, Color bottom, int height = 128)
        {
            var tex = new Texture2D(2, height, TextureFormat.RGBA32, false)
            {
                name = "dp_gradient",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
            var pixels = new Color[2 * height];
            for (int y = 0; y < height; y++)
            {
                float t = y / (float)(height - 1);
                var c = Color.Lerp(bottom, top, t * t * (3f - 2f * t));
                pixels[y * 2] = c;
                pixels[y * 2 + 1] = c;
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            return tex;
        }
    }
}
