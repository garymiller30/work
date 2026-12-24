using JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Imposition.Models.Marks
{
    /// <summary>
    /// зберігаються елементи палітри з яких складається контрольна шкала кольорів
    /// </summary>
    public class ColorPalette
    {
        /// <summary>
        /// ширина елемента палітри за замовчуванням
        /// </summary>
        public double DefaultWidth { get; set; }
        /// <summary>
        /// висота елемента палітри за замовчуванням
        /// </summary>
        public double DefaultHeight { get; set; } 

        public List<MarkColor> BaseColors { get; set; } = new List<MarkColor>();

        public List<IPrimitive> Elements { get; set; } = new List<IPrimitive>();

        public ColorPalette(double w, double h)
        {
            DefaultHeight = h;
            DefaultWidth = w;
        }

        public ColorPalette()
        {
            DefaultHeight = 6;
            DefaultWidth = 5.5;
        }

        public string AddBaseColor(MarkColor color)
        {
            BaseColors.Add(color);
            return color.Id;
        }

        public Group GroupAdd()
        {
            var group = new Group(DefaultWidth, DefaultHeight);
            Elements.Add(group);
            return group;
        }

        public MarkColor? GetBaseColorById(string id)
        {
            var color = BaseColors.FirstOrDefault(x => x.Id == id);
            return color;
        }

        public IPrimitive CreateRectangle(string colorId)
        {
            var rect = FindRectangleByColorId(colorId);
            if (rect == null)
            {
                rect = new Rectangle { FillId = colorId, W = DefaultWidth, H = DefaultHeight };
                Elements.Add(rect);
            }
            return rect;
        }

        public IPrimitive CreateRectangle(string colorId, double tint)
        {
            var rect = FindRectangleByColorId(colorId, tint);
            if (rect == null)
            {
                rect = new Rectangle { FillId = colorId, Tint = tint, W = DefaultWidth, H = DefaultHeight };
                Elements.Add(rect);
            }

            return rect;
        }

        public IPrimitive GetElementById(string item)
        {
            return Elements.FirstOrDefault(x => x.Id == item);
        }

        public Figure CreateFigure()
        {
            var fig = new Figure();
            Elements.Add(fig);
            return fig;

        }

        public Figure CreateFigure(params IPrimitive[] elements)
        {
            var fig = new Figure();
            fig.Primitives.AddRange(elements);
            Elements.Add(fig);
            return fig;
        }

        public Figure CreateFigure(Figure template, string colorId)
        {
            var fig = new Figure { Name = template.Name };

            var json = JsonSerializer.Serialize(template.Primitives, ColorControlBar.SerializerOptions);
            fig.Primitives = JsonSerializer.Deserialize<List<IPrimitive>>(json, ColorControlBar.SerializerOptions)
                ?? new List<IPrimitive>();

            foreach (PrimitiveAbstract primitive in fig.Primitives)
            {
                primitive.Id = Guid.NewGuid().ToString();
                if (!string.IsNullOrEmpty(colorId))
                {
                    if (!string.IsNullOrEmpty(primitive.FillId))
                        primitive.FillId = colorId;
                    if (!string.IsNullOrEmpty(primitive.StrokeId))
                        primitive.StrokeId = colorId;
                }
            }
            Elements.Add(fig);
            return fig;
        }

        public double GetWidth(List<string> rowElements)
        {
            double w = 0;

            double GetGroupWidth(Group group, double defW)
            {
                double gw = 0;
                foreach (var item in group.Items)
                {
                    if (item is Group g2)
                    {
                        gw += GetGroupWidth(g2, defW);
                    }
                    else
                    {
                        gw += defW;
                    }
                }
                return gw;
            }


            foreach (string rowElement in rowElements)
            {
                var item = GetElementById(rowElement);

                if (item is Group group)
                {
                    w += GetGroupWidth(group, DefaultWidth);
                }
                else
                {
                    w += DefaultWidth;
                }

            }

            return w;
        }

        public IPrimitive FindRectangleByColorId(string colorId)
        {
            return Elements.FirstOrDefault(x => (x is Rectangle r) && r.FillId == colorId && r.Tint == 100);
        }

        public IPrimitive FindRectangleByColorId(string colorId, double tint)
        {
            return Elements.FirstOrDefault(x => (x is Rectangle r) && r.FillId == colorId && r.Tint == tint);
        }

        public int RemapMissingColors(Figure figure)
        {
            if (figure?.Primitives == null || BaseColors.Count == 0) return 0;

            var colorMap = new Dictionary<string, string>();
            int nextIdx = 0;
            int remapped = 0;

            string ResolveId(string? id)
            {
                if (string.IsNullOrEmpty(id)) return id ?? string.Empty;
                if (GetBaseColorById(id) != null) return id;

                if (!colorMap.TryGetValue(id, out var replacement))
                {
                    replacement = BaseColors[nextIdx % BaseColors.Count].Id;
                    colorMap[id] = replacement;
                    nextIdx++;
                }

                remapped++;
                return replacement;
            }

            foreach (var prim in figure.Primitives.OfType<PrimitiveAbstract>())
            {
                if (!string.IsNullOrEmpty(prim.FillId))
                    prim.FillId = ResolveId(prim.FillId);
                if (!string.IsNullOrEmpty(prim.StrokeId))
                    prim.StrokeId = ResolveId(prim.StrokeId);
            }

            return remapped;
        }

        public void SyncFigureInGroups(Figure updated)
        {
            if (updated == null) return;

            void SyncItems(List<IPrimitive> items)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i] is Figure fig && fig.Id == updated.Id && !ReferenceEquals(fig, updated))
                    {
                        var json = JsonSerializer.Serialize(updated.Primitives, ColorControlBar.SerializerOptions);
                        fig.Name = updated.Name;
                        fig.Primitives = JsonSerializer.Deserialize<List<IPrimitive>>(json, ColorControlBar.SerializerOptions)
                            ?? new List<IPrimitive>();
                    }
                    else if (items[i] is Group nested)
                    {
                        SyncItems(nested.Items);
                    }
                }
            }

            foreach (var group in Elements.OfType<Group>())
            {
                SyncItems(group.Items);
            }
        }

        public void ReplaceColor(string colorId, MarkColor color)
        {
            var idx = BaseColors.FindIndex(x => x.Id == colorId);
            if (idx >= 0)
            {
                var old = BaseColors[idx];
                var replacement = color.Clone(preserveId: false);
                replacement.Id = colorId;
                replacement.IsDynamicSlot = old.IsDynamicSlot;
                replacement.SlotIndex = old.SlotIndex;
                BaseColors[idx] = replacement;
            }
        }
    }
}