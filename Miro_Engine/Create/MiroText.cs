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

using BH.oM.Adapters.Miro;
using BH.oM.Base.Attributes;
using BH.oM.Geometry;
using BH.oM.Quantities.Attributes;
using System.ComponentModel;

namespace BH.Engine.Adapters.Miro
{
    public static partial class Create
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [Description("Creates a MiroText object representing a free-standing text item on a Miro board. \n" +
            "Push this object via the MiroAdapter to add the text element to a board.")]
        [Input("content", "Text content to display. Miro wraps plain strings in a <p> tag automatically.")]
        [Input("position", "Centre of the text on the board, in Rhino's convention (Y upwards in the Top view). Z is ignored. Defaults to the canvas centre when null.")]
        [Input("width", "Width of the text box in Miro board units.")]
        [Input("rotation", "Rotation about the centre in radians, anticlockwise positive as seen in Rhino's Top view.", typeof(Angle))]
        [Input("style", "Optional style controlling text colour, font size, and alignment. Uses defaults when null.")]
        [Output("text", "A MiroText object ready to be pushed via the MiroAdapter.")]
        public static MiroText MiroText(
            string content = "",
            Point position = null,
            double width = 200,
            double rotation = 0,
            MiroTextStyle style = null)
        {
            return new MiroText
            {
                Content = content,
                Style = style ?? new MiroTextStyle(),
                Position = new Point { X = position?.X ?? 0, Y = position?.Y ?? 0, Z = 0 },
                Width = width,
                Rotation = rotation
            };
        }

        /***************************************************/
    }
}
