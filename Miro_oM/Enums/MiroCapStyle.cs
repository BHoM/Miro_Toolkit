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
    [Description("Style of the cap (such as an arrowhead) drawn at an end of a Miro connector.")]
    public enum MiroCapStyle
    {
        [Description("No cap.")]
        None,
        [Description("Arrowhead with a notched back.")]
        Stealth,
        [Description("Arrowhead with a notched back and rounded corners.")]
        RoundedStealth,
        [Description("Outlined diamond.")]
        Diamond,
        [Description("Filled diamond.")]
        FilledDiamond,
        [Description("Outlined oval.")]
        Oval,
        [Description("Filled oval.")]
        FilledOval,
        [Description("Open arrowhead.")]
        Arrow,
        [Description("Outlined triangle.")]
        Triangle,
        [Description("Filled triangle.")]
        FilledTriangle,
        [Description("Entity relationship diagram cap: one.")]
        ErdOne,
        [Description("Entity relationship diagram cap: many.")]
        ErdMany,
        [Description("Entity relationship diagram cap: one and only one.")]
        ErdOnlyOne,
        [Description("Entity relationship diagram cap: zero or one.")]
        ErdZeroOrOne,
        [Description("Entity relationship diagram cap: one or many.")]
        ErdOneOrMany,
        [Description("Entity relationship diagram cap: zero or many.")]
        ErdZeroOrMany,
        [Description("Cap style reported by Miro as unknown, or not recognised.")]
        Unknown
    }
}
