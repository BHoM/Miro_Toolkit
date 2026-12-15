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

using BH.oM.Analytical.Elements;
using BH.oM.Base;
using BH.oM.Geometry;
using System.ComponentModel;

namespace BH.oM.Workflow
{
    [Description("A step or piece of information in a workflow: an input, a process or an output. Nodes are joined by Links. \n" +
        "Attach an Effort fragment to record how long the node takes.")]
    public class Node : BHoMObject, INode
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Centre of the node in the workflow diagram.")]
        public virtual Point Position { get; set; } = new Point();

        [Description("Text shown on the node.")]
        public virtual string Text { get; set; } = "";

        [Description("Role of the node in its workflow: input, process or output. It should match the list of the Workflow that holds the node.")]
        public virtual NodeRole Role { get; set; } = NodeRole.Undefined;

        [Description("Kind of information or deliverable the node represents.")]
        public virtual NodeType Type { get; set; } = NodeType.Undefined;

        [Description("Person, team or organisation responsible for the node.")]
        public virtual string Owner { get; set; } = "";

        [Description("Discipline responsible for the node, e.g. 'Structures'.")]
        public virtual string Discipline { get; set; } = "";

        [Description("Shape used to draw the node in the workflow diagram.")]
        public virtual NodeShape Shape { get; set; } = NodeShape.Undefined;

        [Description("Fill colour of the node as a hexadecimal colour code (e.g. '#ffffff').")]
        public virtual string Colour { get; set; } = "#ffffff";

        /***************************************************/
    }
}
