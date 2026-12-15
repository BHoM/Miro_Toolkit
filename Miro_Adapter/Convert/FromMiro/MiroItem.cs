/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2026, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *
 *
 * The BHoM is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Lesser General Public License as published by
 * the Free Software Foundation, either version 3.0 of the License, or
 * (at your option) any later version.
 *
 * The BHoM is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU Lesser General Public License for more details.
 *
 * You should have received a copy of the GNU Lesser General Public License
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.
 */

using BH.Engine.Adapter;
using BH.oM.Adapters.Miro;
using BH.oM.Adapters.Miro.Fragments;
using BH.oM.Base;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace BH.Adapter.Miro
{
    public static partial class Convert
    {
        /***************************************************/
        /**** Public Methods - FromMiro                 ****/
        /***************************************************/

        public static MiroItem ItemFromMiro(this string json, string boardId)
        {
            CustomObject j = json.ParseJson();
            if (j == null)
                return null;

            MiroItem item = ParseItem(j, boardId);
            if (item == null)
                BH.Engine.Base.Compute.RecordNote($"The Miro item is of type '{j.Text("type")}', which is not modelled in the BHoM. Only sticky notes, shapes and text are converted.");

            return item;
        }

        /***************************************************/

        // Converts one page of a GET /items response. The cursor for the next page is empty on the last page.
        // Items of types not modelled in the BHoM are skipped and their types listed, so the caller can report them once.
        public static List<MiroItem> ItemsFromMiro(this string json, string boardId, out string cursor, out List<string> skippedTypes)
        {
            List<MiroItem> items = new List<MiroItem>();
            skippedTypes = new List<string>();

            CustomObject root = json.ParseJson();
            cursor = root.Text("cursor");

            IEnumerable data = root.Value("data") as IEnumerable;
            if (data == null)
                return items;

            foreach (CustomObject j in data.OfType<CustomObject>())
            {
                MiroItem item = ParseItem(j, boardId);
                if (item != null)
                    items.Add(item);
                else
                    skippedTypes.Add(j.Text("type"));
            }

            return items;
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // Returns null for item types not modelled in the BHoM.
        private static MiroItem ParseItem(CustomObject j, string boardId)
        {
            if (j == null)
                return null;

            MiroItem item;
            switch (j.Text("type"))
            {
                case "sticky_note":
                    item = ParseStickyNote(j);
                    break;
                case "shape":
                    item = ParseShape(j);
                    break;
                case "text":
                    item = ParseText(j);
                    break;
                default:
                    return null;
            }

            CustomObject geometry = j.Child("geometry");
            item.Position = j.Child("position").PositionFromMiro();
            item.Width = geometry.Number("width", 0);
            item.Height = geometry.Number("height", 0);
            item.Rotation = RotationFromMiro(geometry.Number("rotation", 0));
            item.ParentId = j.Child("parent").Text("id");
            item.SetAdapterId(new MiroId { Id = j.Text("id"), BoardId = boardId });

            return item;
        }

        private static MiroStickyNote ParseStickyNote(CustomObject j)
        {
            CustomObject data = j.Child("data");
            CustomObject style = j.Child("style");

            return new MiroStickyNote
            {
                Content = HtmlToText(data.Text("content")),
                Shape = ParseStickyNoteShape(data.Text("shape")),
                Style = new MiroStickyNoteStyle
                {
                    FillColour = ParseStickyNoteColour(style.Text("fillColor")),
                    TextAlign = ParseTextAlign(style.Text("textAlign")),
                    TextAlignVertical = ParseTextAlignVertical(style.Text("textAlignVertical"))
                }
            };
        }

        private static MiroShape ParseShape(CustomObject j)
        {
            CustomObject data = j.Child("data");
            CustomObject style = j.Child("style");

            return new MiroShape
            {
                ShapeType = ParseShapeType(data.Text("shape")),
                Content = HtmlToText(data.Text("content")),
                Style = new MiroShapeStyle
                {
                    FillColour = style.Text("fillColor", "#ffffff"),
                    BorderColour = style.Text("borderColor", "#1a1a1a"),
                    Colour = style.Text("color", "#1a1a1a"),
                    TextAlign = ParseTextAlign(style.Text("textAlign")),
                    TextAlignVertical = ParseTextAlignVertical(style.Text("textAlignVertical")),
                    BorderStyle = ParseBorderStyle(style.Text("borderStyle"))
                }
            };
        }

        private static MiroText ParseText(CustomObject j)
        {
            CustomObject data = j.Child("data");
            CustomObject style = j.Child("style");

            return new MiroText
            {
                Content = HtmlToText(data.Text("content")),
                Style = new MiroTextStyle
                {
                    Colour = style.Text("color", "#1a1a1a"),
                    TextAlign = ParseTextAlign(style.Text("textAlign")),
                    FillColour = style.Text("fillColor", "transparent")
                }
            };
        }

        // Miro stores content as HTML: text typed in the Miro UI comes back as "<p>...</p>".
        // Paragraphs and line breaks become new lines, other tags are dropped and entities such as &amp; are decoded.
        private static string HtmlToText(string html)
        {
            if (string.IsNullOrEmpty(html))
                return "";

            string text = Regex.Replace(html, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
            text = Regex.Replace(text, @"</p\s*>", "\n", RegexOptions.IgnoreCase);
            text = Regex.Replace(text, @"<[^>]*>", "");
            text = WebUtility.HtmlDecode(text);

            return text.Trim('\n', '\r');
        }

        private static MiroStickyNoteShape ParseStickyNoteShape(string value)
        {
            return value == "rectangle" ? MiroStickyNoteShape.Rectangle : MiroStickyNoteShape.Square;
        }

        private static MiroStickyNoteColour ParseStickyNoteColour(string value)
        {
            switch (value)
            {
                case "yellow":      return MiroStickyNoteColour.Yellow;
                case "orange":      return MiroStickyNoteColour.Orange;
                case "light_green": return MiroStickyNoteColour.LightGreen;
                case "green":       return MiroStickyNoteColour.Green;
                case "dark_green":  return MiroStickyNoteColour.DarkGreen;
                case "cyan":        return MiroStickyNoteColour.Cyan;
                case "light_pink":  return MiroStickyNoteColour.LightPink;
                case "pink":        return MiroStickyNoteColour.Pink;
                case "violet":      return MiroStickyNoteColour.Violet;
                case "red":         return MiroStickyNoteColour.Red;
                case "light_blue":  return MiroStickyNoteColour.LightBlue;
                case "blue":        return MiroStickyNoteColour.Blue;
                case "dark_blue":   return MiroStickyNoteColour.DarkBlue;
                case "gray":        return MiroStickyNoteColour.Gray;
                case "black":       return MiroStickyNoteColour.Black;
                default:            return MiroStickyNoteColour.LightYellow;
            }
        }

        private static MiroShapeType ParseShapeType(string value)
        {
            switch (value)
            {
                case "round_rectangle": return MiroShapeType.RoundRectangle;
                case "circle":          return MiroShapeType.Circle;
                case "triangle":        return MiroShapeType.Triangle;
                case "rhombus":         return MiroShapeType.Rhombus;
                case "parallelogram":   return MiroShapeType.Parallelogram;
                case "trapezoid":       return MiroShapeType.Trapezoid;
                case "pentagon":        return MiroShapeType.Pentagon;
                case "hexagon":         return MiroShapeType.Hexagon;
                case "octagon":         return MiroShapeType.Octagon;
                case "star":            return MiroShapeType.Star;
                case "cross":           return MiroShapeType.Cross;
                case "arrow":           return MiroShapeType.Arrow;
                case "callout":         return MiroShapeType.Callout;
                default:                return MiroShapeType.Rectangle;
            }
        }

        private static MiroTextAlign ParseTextAlign(string value)
        {
            switch (value)
            {
                case "left":  return MiroTextAlign.Left;
                case "right": return MiroTextAlign.Right;
                default:      return MiroTextAlign.Center;
            }
        }

        private static MiroTextAlignVertical ParseTextAlignVertical(string value)
        {
            switch (value)
            {
                case "top":    return MiroTextAlignVertical.Top;
                case "bottom": return MiroTextAlignVertical.Bottom;
                default:       return MiroTextAlignVertical.Middle;
            }
        }

        private static MiroBorderStyle ParseBorderStyle(string value)
        {
            switch (value)
            {
                case "dotted": return MiroBorderStyle.Dotted;
                case "dashed": return MiroBorderStyle.Dashed;
                default:       return MiroBorderStyle.Normal;
            }
        }

        /***************************************************/
    }
}
