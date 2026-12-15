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
using System;
using System.ComponentModel;

namespace BH.Engine.Adapters.Miro
{
    public static partial class Query
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [Description("Gets the axis-aligned bounding box of a Miro item, from its centre, width, height and rotation, in Rhino's convention (Y upwards in the Top view). \n" +
            "The box is flat, at Z = 0. A rotated item gives the box that encloses the rotated outline.")]
        [Input("item", "The Miro item to get the bounding box of.")]
        [Output("box", "The axis-aligned bounding box of the item, or null if the item has no position.")]
        public static BoundingBox BoundingBox(this MiroItem item)
        {
            if (item == null)
            {
                Base.Compute.RecordError("Cannot get the bounding box of a null Miro item.");
                return null;
            }

            if (item.Position == null)
            {
                Base.Compute.RecordError("Cannot get the bounding box of a Miro item with no position.");
                return null;
            }

            if (item.Height <= 0)
                Base.Compute.RecordWarning("The Miro item's height is 0, which means Miro sizes it from its content. The bounding box has no height. Pull the item after pushing it to get the height Miro gave it.");

            double halfWidth = Math.Max(item.Width, 0) / 2;
            double halfHeight = Math.Max(item.Height, 0) / 2;
            double cos = Math.Abs(Math.Cos(item.Rotation));
            double sin = Math.Abs(Math.Sin(item.Rotation));

            double extentX = halfWidth * cos + halfHeight * sin;
            double extentY = halfWidth * sin + halfHeight * cos;

            return new BoundingBox
            {
                Min = new Point { X = item.Position.X - extentX, Y = item.Position.Y - extentY, Z = 0 },
                Max = new Point { X = item.Position.X + extentX, Y = item.Position.Y + extentY, Z = 0 }
            };
        }

        /***************************************************/
    }
}
