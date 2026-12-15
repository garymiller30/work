using Ghostscript.NET.Rasterizer;
using JobSpace.Profiles;
using JobSpace.Static.Pdf.Imposition.Drawers.Screen;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.Statuses;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Imposition.Services
{
    public class MarksService
    {
        Profile _profile;

        public MarksService(Profile profile)
        {
            _profile = profile;
        }
        public List<MarksContainer> Marks { get; set; }

        public MarksContainer CreateGroup(string name)
        {
            MarksContainer container = new MarksContainer() { Name = name };
            Marks.Add(container);
            SaveResourceMarks();
            return container;
        }

        public MarksContainer CreateGroup(string name, MarksContainer container)
        {
            MarksContainer group = new MarksContainer() { Name = name };
            group.ParentId = container.Id;
            container.Containers.Add(group);
            SaveResourceMarks();
            return group;
        }

        public List<MarksContainer> GetResourceMarks()
        {
            if (Marks == null) LoadResourceMarks();

            return Marks;
        }

        public void LoadResourceMarks()
        {
            Marks = _profile.ImposService.LoadResourceMarks();
        }

        public void SaveResourceMarks()
        {
            _profile.ImposService.SaveResourceMarks(Marks);
        }

        public void DeleteGroup(MarksContainer group)
        {
            if (group.ParentId == null)
            {
                Marks.Remove(group);
                SaveResourceMarks();
            }
            else
            {
                var parent = FindParent(Marks, group.ParentId);

                if (parent != null)
                {
                    parent.Containers.Remove(group);
                    SaveResourceMarks();
                }
            }
        }

        public bool DeleteGroup(List<MarksContainer> group, MarksContainer container)
        {
            if (container.ParentId == null)
            {
                group.Remove(container);
                return true;
            }
            else
            {
                var parent = FindParent(Marks, container.ParentId);

                if (parent != null)
                {
                    parent.Containers.Remove(container);
                    return true;
                }
            }

            return false;
        }

        private MarksContainer FindParent(List<MarksContainer> marks, string parentId)
        {
            foreach (MarksContainer mark in marks)
            {
                if (mark.Id == parentId) return mark;

                var parent = FindParent(mark.Containers, parentId);
                if (parent != null) return parent;
            }

            return null;
        }

        public void AddMark(MarksContainer container, MarksContainer mark)
        {
            container.Containers.Add(mark);
            SaveResourceMarks();
        }

        public void AddMark(MarksContainer container, PdfMark mark)
        {
            container.Pdf.Add(mark);
            SaveResourceMarks();
        }

        public void AddMark(MarksContainer container, TextMark mark)
        {
            container.Text.Add(mark);
            SaveResourceMarks();
        }

        public void AddMark(MarksContainer container, ColorControlBar mark)
        {
            container.ColorBars.Add(mark);
            SaveResourceMarks();
        }

        public void DeleteMark(ColorControlBar bar)
        {
            MarksContainer parent = FindColorBarParent(Marks, bar.Id);
            if (parent == null) return;

            parent.ColorBars.Remove(bar);
            SaveResourceMarks();
        }

        private MarksContainer FindColorBarParent(List<MarksContainer> marks, string id)
        {
            foreach (MarksContainer mark in marks)
            {
                if (mark.ColorBars.Any(x => x.Id == id)) return mark;

                var parent = FindColorBarParent(mark.Containers, id);
                if (parent != null) return parent;
            }
            return null;
        }

        public void DeleteMark(PdfMark pdfMark)
        {
            MarksContainer parent = FindPdfMarkParent(Marks, pdfMark.Id);
            if (parent == null) return;

            parent.Pdf.Remove(pdfMark);
            SaveResourceMarks();
        }

        public void DeleteMark(TextMark mark)
        {
            MarksContainer parent = FindTextMarkParent(Marks, mark.Id);
            if (parent == null) return;

            parent.Text.Remove(mark);
            SaveResourceMarks();
        }

        private MarksContainer FindTextMarkParent(List<MarksContainer> marks, string id)
        {

            foreach (MarksContainer mark in marks)
            {
                foreach (var txtMark in mark.Text)
                {
                    if (txtMark.Id == id) return mark;
                }

                var parent = FindTextMarkParent(mark.Containers, id);
                if (parent != null) return parent;
            }

            return null;
        }

        private MarksContainer FindPdfMarkParent(List<MarksContainer> marks, string id)
        {
            foreach (MarksContainer mark in marks)
            {
                foreach (var pdfMark in mark.Pdf)
                {
                    if (pdfMark.Id == id) return mark;
                }

                var parent = FindPdfMarkParent(mark.Containers, id);
                if (parent != null) return parent;
            }

            return null;
        }

        //public static T Duplicate<T>(T mark)
        //{
        //    var str = JsonSerializer.Serialize(mark);

        //    return JsonSerializer.Deserialize<T>(str);
        //}

        public static TextMark Duplicate(TextMark mark)
        {
            var str = JsonSerializer.Serialize(mark);
            var m = JsonSerializer.Deserialize<TextMark>(str);
            m.Id = Guid.NewGuid().ToString();
            return  m;
        }
        public static PdfMark Duplicate(PdfMark mark)
        {
            var str = JsonSerializer.Serialize(mark);
            var m = JsonSerializer.Deserialize<PdfMark>(str);
            m.Id = Guid.NewGuid().ToString();
            return m;
        }

        public static ColorControlBar Duplicate(ColorControlBar bar)
        {
            var m = bar.Clone();
            m.Id = Guid.NewGuid().ToString();
            return m;
        }

        public static MarksContainer Duplicate(MarksContainer container)
        {
            var str = JsonSerializer.Serialize(container, ColorControlBar.SerializerOptions);
            var m = JsonSerializer.Deserialize<MarksContainer>(str, ColorControlBar.SerializerOptions);
            m.Id = Guid.NewGuid().ToString();
            return m;
        }

        public static Image GetBitmapFront(PdfMark mark)
        {
            var png_path = Path.Combine(Path.GetDirectoryName(mark.File.FileName), Path.GetFileNameWithoutExtension(mark.File.FileName)) + ".png";

            if (!File.Exists(png_path))
            {
                Rasterize(mark.File.FileName);
            }

            if (File.Exists(png_path))
            {
                Bitmap img = new Bitmap(png_path);
                Bitmap scaledBitmap = new Bitmap(
                    (int)(mark.GetW(null)*ScreenDrawer.ZoomFactor),
                    (int)(mark.GetH(null)*ScreenDrawer.ZoomFactor));
              
                using (Graphics g = Graphics.FromImage(scaledBitmap))
                {
                    // Set the interpolation mode for high-quality scaling
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                    // Draw the scaled image
                    g.DrawImage(img, 0, 0, 
                        (int)(mark.GetW(null)*ScreenDrawer.ZoomFactor), 
                        (int)(mark.GetH(null)*ScreenDrawer.ZoomFactor));
                }
                img.Dispose();
                return scaledBitmap;
            }

            return null;
        }

        


        public static void Rasterize(string pdfFile)
        {
            string outputPath = $"{Path.GetDirectoryName(pdfFile)}\\{Path.GetFileNameWithoutExtension(pdfFile)}.png";
            using (var rasterizer = new GhostscriptRasterizer())
            {
                using (var fs = new FileStream(pdfFile, FileMode.Open, FileAccess.Read))
                {
                    rasterizer.Open(fs);

                    using (SKBitmap bitmap = rasterizer.GetPage(72, 1))
                    using (SKImage image = SKImage.FromBitmap(bitmap))
                    using (SKData data = image.Encode(SKEncodedImageFormat.Png, 100))
                    using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        data.SaveTo(outStream);
                    }
                }
            }
        }
    }
}
