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

using System.ComponentModel;

namespace BH.oM.Adapters.Miro
{
    [Description("One item as returned by Miro, with the facts the MiroAdapter needs to place, group and report it on Pull. \n" +
        "Items of types not modelled in the BHoM have a record too, so a connector joined to one can still be matched to its frame.")]
    public class ItemRecord
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("The converted item. Null when the item's type is not modelled in the BHoM.")]
        public virtual MiroItem Item { get; set; } = null;

        [Description("Miro's identifier for the item.")]
        public virtual string Id { get; set; } = "";

        [Description("Miro's name for the type of the item, e.g. 'sticky_note' or 'image'.")]
        public virtual string Type { get; set; } = "";

        [Description("Identifier of the frame the item is inside. Empty for items placed directly on the canvas.")]
        public virtual string ParentId { get; set; } = "";

        [Description("True when Miro gave the item's position from the top-left corner of its parent frame, rather than on the board.")]
        public virtual bool IsFrameRelative { get; set; } = false;

        [Description("Miro's name for the outline of a shape that has no matching MiroShapeType, otherwise empty.")]
        public virtual string UnknownShape { get; set; } = "";

        /***************************************************/
    }
}
