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

using System.Collections.Generic;
using System.ComponentModel;

namespace BH.oM.Adapters.Miro
{
    [Description("A frame on a Miro board, which groups the items placed inside it and the connectors between them. \n" +
        "The frame title is held in Name.")]
    public class MiroFrame : MiroItem
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Background fill colour as a hexadecimal colour code (e.g. '#ffffff'). The default, '#ffffffff', is transparent in Miro.")]
        public virtual string FillColour { get; set; } = "#ffffffff";

        [Description("Items placed inside the frame.")]
        public virtual List<MiroItem> Items { get; set; } = new List<MiroItem>();

        [Description("Connectors with both ends joined to items inside the frame.")]
        public virtual List<MiroConnector> Connectors { get; set; } = new List<MiroConnector>();

        /***************************************************/
    }
}
