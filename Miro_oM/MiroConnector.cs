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
using BH.oM.Quantities.Attributes;
using System;
using System.ComponentModel;

namespace BH.oM.Adapters.Miro
{
    [Description("A connector line joining two items on a Miro board. \n" +
        "It has no position or size of its own, because both follow from the items it joins.")]
    public class MiroConnector : BHoMObject
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Miro id of the item the connector starts from, as held in the MiroId fragment of that item.")]
        public virtual string Start { get; set; } = "";

        [Description("Miro id of the item the connector ends at, as held in the MiroId fragment of that item.")]
        public virtual string End { get; set; } = "";

        [Description("Visual style properties controlling the line, end caps, and caption placement of the connector.")]
        public virtual MiroConnectorStyle Style { get; set; } = new MiroConnectorStyle();

        [Description("Caption displayed on the connector. Leave its Content empty for no caption. \n" +
            "The caption is placed by ContentPosition, so the Position, Width, Height and Rotation of this text are not used.")]
        public virtual MiroText Content { get; set; } = new MiroText();

        [Ratio]
        [Description("Position of the caption along the connector, as a value between 0 (start) and 1 (end).")]
        public virtual double ContentPosition { get; set; } = 0.5;

        [Description("Date and time the connector was created, in UTC. Populated on Pull; ignored on Push. The default value means not set.")]
        public virtual DateTime DateCreated { get; set; } = default(DateTime);

        [Description("Date and time the connector was last modified, in UTC. Populated on Pull; ignored on Push. The default value means not set.")]
        public virtual DateTime LastModified { get; set; } = default(DateTime);

        /***************************************************/
    }
}
