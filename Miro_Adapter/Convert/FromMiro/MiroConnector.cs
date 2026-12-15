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
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BH.Adapter.Miro
{
    public static partial class Convert
    {
        /***************************************************/
        /**** Public Methods - FromMiro                 ****/
        /***************************************************/

        public static MiroConnector ConnectorFromMiro(this string json, string boardId)
        {
            CustomObject j = json.ParseJson();
            return j == null ? null : ParseConnector(j, boardId);
        }

        /***************************************************/

        // Converts one page of a GET /connectors response.
        public static List<MiroConnector> ConnectorsFromMiro(this string json, string boardId)
        {
            return json.ParseJson().DataObjects().Select(j => ParseConnector(j, boardId)).ToList();
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        private static MiroConnector ParseConnector(CustomObject j, string boardId)
        {
            CustomObject style = j.Child("style");

            IEnumerable captionData = j.Value("captions") as IEnumerable;
            List<CustomObject> captions = captionData == null ? new List<CustomObject>() : captionData.OfType<CustomObject>().ToList();
            CustomObject caption = captions.FirstOrDefault();

            if (captions.Count > 1)
                BH.Engine.Base.Compute.RecordWarning($"Miro connector {j.Text("id")} has {captions.Count} captions. Only the first was read.");

            MiroConnector connector = new MiroConnector
            {
                Start = j.Child("startItem").Text("id"),
                End = j.Child("endItem").Text("id"),
                Style = new MiroConnectorStyle
                {
                    Shape = ParseConnectorShape(j.Text("shape")),
                    Colour = style.Text("strokeColor", "#000000"),
                    StartCap = ParseCapStyle(style.Text("startStrokeCap", "none")),
                    EndCap = ParseCapStyle(style.Text("endStrokeCap", "stealth")),
                    TextAlignVertical = ParseTextAlignVertical(caption.Text("textAlignVertical")),
                    TextOrientation = style.Text("textOrientation") == "horizontal" ? MiroTextOrientation.Horizontal : MiroTextOrientation.Aligned
                },
                Content = new MiroText
                {
                    Content = HtmlToText(caption.Text("content")),
                    Style = new MiroTextStyle
                    {
                        Colour = style.Text("color", "#1a1a1a"),
                        FontSize = (int)Math.Round(ParseNumber(style.Text("fontSize"), 14))
                    }
                },
                ContentPosition = ParseNumber(caption.Text("position").TrimEnd('%', ' '), 50) / 100,
                DateCreated = j.Date("createdAt"),
                LastModified = j.Date("modifiedAt")
            };
            connector.SetAdapterId(new MiroId { Id = j.Text("id"), BoardId = boardId });

            return connector;
        }

        // Miro writes some numbers as text, such as a font size of "15" or a caption position of "50%".
        private static double ParseNumber(string text, double fallback)
        {
            double number;
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number) ? number : fallback;
        }

        private static MiroConnectorShape ParseConnectorShape(string value)
        {
            switch (value)
            {
                case "straight": return MiroConnectorShape.Straight;
                case "elbowed":  return MiroConnectorShape.Elbow;
                default:         return MiroConnectorShape.Curved;
            }
        }

        private static MiroCapStyle ParseCapStyle(string value)
        {
            switch (value)
            {
                case "none":              return MiroCapStyle.None;
                case "stealth":           return MiroCapStyle.Stealth;
                case "rounded_stealth":   return MiroCapStyle.RoundedStealth;
                case "diamond":           return MiroCapStyle.Diamond;
                case "filled_diamond":    return MiroCapStyle.FilledDiamond;
                case "oval":              return MiroCapStyle.Oval;
                case "filled_oval":       return MiroCapStyle.FilledOval;
                case "arrow":             return MiroCapStyle.Arrow;
                case "triangle":          return MiroCapStyle.Triangle;
                case "filled_triangle":   return MiroCapStyle.FilledTriangle;
                case "erd_one":           return MiroCapStyle.ErdOne;
                case "erd_many":          return MiroCapStyle.ErdMany;
                case "erd_only_one":      return MiroCapStyle.ErdOnlyOne;
                case "erd_zero_or_one":   return MiroCapStyle.ErdZeroOrOne;
                case "erd_one_or_many":   return MiroCapStyle.ErdOneOrMany;
                case "erd_zero_or_many":  return MiroCapStyle.ErdZeroOrMany;
                default:                  return MiroCapStyle.Unknown;
            }
        }

        /***************************************************/
    }
}
