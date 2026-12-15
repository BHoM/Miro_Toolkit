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

using BH.oM.Base;
using BH.oM.Geometry;
using BH.oM.Quantities.Attributes;
using System;
using System.ComponentModel;

namespace BH.oM.Adapters.Miro
{
    [Description("Abstract base class for all items that can be placed on a Miro board, \n" +
        "such as sticky notes, shapes, and text elements.")]
    public abstract class MiroItem : BHoMObject
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Centre of the item on the board, with Z = 0. Follows Rhino's convention: X to the right and Y upwards as seen in the Top view, \n" +
            "so a board viewed in plan in Rhino matches Miro. The origin is the centre of the board canvas, and 1 Miro board unit is 1 model unit.")]
        public virtual Point Position { get; set; } = new Point();

        [Description("Width of the item in Miro board units.")]
        public virtual double Width { get; set; } = 200.0;

        [Description("Height of the item in Miro board units. 0 lets Miro size the item from its content. \n" +
            "Sticky notes are sized from their width only, so their height is ignored on Push.")]
        public virtual double Height { get; set; } = 0.0;

        [Angle]
        [Description("Rotation of the item about its centre, in radians, anticlockwise positive as seen in Rhino's Top view. Sticky notes are not rotated by Miro.")]
        public virtual double Rotation { get; set; } = 0.0;

        [Description("Identifier of the parent frame if this item is nested inside a Miro frame. \n" +
            "Leave empty to place the item directly on the canvas.")]
        public virtual string ParentId { get; set; } = "";

        [Description("Date and time the item was created, in UTC. Populated on Pull; ignored on Push. The default value means not set.")]
        public virtual DateTime DateCreated { get; set; } = default(DateTime);

        [Description("Date and time the item was last modified, in UTC. Populated on Pull; ignored on Push. The default value means not set.")]
        public virtual DateTime LastModified { get; set; } = default(DateTime);

        /***************************************************/
    }
}
