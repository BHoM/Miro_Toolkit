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

using BH.oM.Quantities.Attributes;
using System.ComponentModel;

namespace BH.oM.Adapters.Miro
{
    [Description("A caption on a Miro connector. Its colour, font size and orientation are set for all captions together, by the style of the connector.")]
    public class MiroCaption
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Text of the caption.")]
        public virtual string Content { get; set; } = "";

        [Ratio]
        [Description("Position of the caption along the connector, as a value between 0 (start) and 1 (end).")]
        public virtual double Position { get; set; } = 0.5;

        [Description("Vertical alignment of the caption relative to the connector line.")]
        public virtual MiroTextAlignVertical TextAlignVertical { get; set; } = MiroTextAlignVertical.Middle;

        /***************************************************/
    }
}
