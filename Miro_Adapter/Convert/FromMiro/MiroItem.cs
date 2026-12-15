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
            return json.ItemRecordFromMiro(boardId)?.Item;
        }

        /***************************************************/

        public static ItemRecord ItemRecordFromMiro(this string json, string boardId)
        {
            CustomObject j = json.ParseJson();
            return j == null ? null : ParseItemRecord(j, boardId);
        }

        /***************************************************/

        // Converts one page of a GET /items response.
        public static List<ItemRecord> ItemRecordsFromMiro(this string json, string boardId)
        {
            return json.ParseJson().DataObjects().Select(j => ParseItemRecord(j, boardId)).ToList();
        }

        /***************************************************/

        // The cursor for the next page of a paged response. Empty on the last page.
        public static string CursorFromMiro(this string json)
        {
            return json.ParseJson().Text("cursor");
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        private static IEnumerable<CustomObject> DataObjects(this CustomObject root)
        {
            IEnumerable data = root.Value("data") as IEnumerable;
            return data == null ? new List<CustomObject>() : data.OfType<CustomObject>();
        }

        private static ItemRecord ParseItemRecord(CustomObject j, string boardId)
        {
            string parentId = j.Child("parent").Text("id");
            string relativeTo = j.Child("position").Text("relativeTo");
            string shape = j.Text("type") == "shape" ? j.Child("data").Text("shape") : "";
            MiroShapeType shapeType;

            return new ItemRecord
            {
                Item = ParseItem(j, boardId),
                Id = j.Text("id"),
                Type = j.Text("type"),
                ParentId = parentId,
                IsFrameRelative = relativeTo == "parent_top_left" || (relativeTo == "" && parentId != ""),
                UnknownShape = shape == "" || TryParseShapeType(shape, out shapeType) ? "" : shape
            };
        }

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
                case "frame":
                    item = ParseFrame(j);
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
            item.DateCreated = j.Date("createdAt");
            item.LastModified = j.Date("modifiedAt");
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
            MiroShapeType shapeType;
            TryParseShapeType(value, out shapeType);
            return shapeType;
        }

        // Returns false, with a rectangle, for outlines that have no MiroShapeType.
        private static bool TryParseShapeType(string value, out MiroShapeType shapeType)
        {
            switch (value)
            {
                case "rectangle":                     shapeType = MiroShapeType.Rectangle; return true;
                case "round_rectangle":               shapeType = MiroShapeType.RoundRectangle; return true;
                case "circle":                        shapeType = MiroShapeType.Circle; return true;
                case "triangle":                      shapeType = MiroShapeType.Triangle; return true;
                case "rhombus":                       shapeType = MiroShapeType.Rhombus; return true;
                case "parallelogram":                 shapeType = MiroShapeType.Parallelogram; return true;
                case "trapezoid":                     shapeType = MiroShapeType.Trapezoid; return true;
                case "pentagon":                      shapeType = MiroShapeType.Pentagon; return true;
                case "hexagon":                       shapeType = MiroShapeType.Hexagon; return true;
                case "octagon":                       shapeType = MiroShapeType.Octagon; return true;
                case "star":                          shapeType = MiroShapeType.Star; return true;
                case "cross":                         shapeType = MiroShapeType.Cross; return true;
                case "right_arrow":                   shapeType = MiroShapeType.Arrow; return true;
                case "arrow":                         shapeType = MiroShapeType.Arrow; return true;
                case "wedge_round_rectangle_callout": shapeType = MiroShapeType.Callout; return true;
                case "callout":                       shapeType = MiroShapeType.Callout; return true;
                case "left_arrow":                    shapeType = MiroShapeType.LeftArrow; return true;
                case "left_right_arrow":              shapeType = MiroShapeType.LeftRightArrow; return true;
                case "flow_chart_predefined_process": shapeType = MiroShapeType.PredefinedProcess; return true;
                case "cloud":                         shapeType = MiroShapeType.Cloud; return true;
                case "can":                           shapeType = MiroShapeType.Can; return true;
                case "left_brace":                    shapeType = MiroShapeType.LeftBrace; return true;
                case "right_brace":                   shapeType = MiroShapeType.RightBrace; return true;
                default:                              shapeType = MiroShapeType.Rectangle; return false;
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
