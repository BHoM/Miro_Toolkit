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
using System.Collections.Generic;
using System.ComponentModel;

namespace BH.oM.Workflow
{
    [Description("A workflow, described by its inputs, processes and outputs and the links between them. It does not depend on the software it was drawn in.")]
    public class Workflow : BHoMObject
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Name of the project the workflow belongs to.")]
        public virtual string ProjectName { get; set; } = "";

        [Description("Number of the project the workflow belongs to. Held as text, so leading zeros and letters are kept.")]
        public virtual string ProjectNumber { get; set; } = "";

        [Description("Nodes the workflow starts from.")]
        public virtual List<Node> Inputs { get; set; } = new List<Node>();

        [Description("Nodes that turn inputs into outputs.")]
        public virtual List<Node> Processes { get; set; } = new List<Node>();

        [Description("Nodes the workflow produces.")]
        public virtual List<Node> Outputs { get; set; } = new List<Node>();

        [Description("Links between the nodes. Each link starts and ends at a node held in Inputs, Processes or Outputs.")]
        public virtual List<Link> Links { get; set; } = new List<Link>();

        [Description("Scale of work the workflow describes.")]
        public virtual WorkflowType Type { get; set; } = WorkflowType.Undefined;

        [Description("Main discipline the workflow belongs to, e.g. 'Structures'.")]
        public virtual string Discipline { get; set; } = "";

        [Description("Project stage the workflow applies to, e.g. 'RIBA Stage 3'.")]
        public virtual string Stage { get; set; } = "";

        [Description("Description of the workflow and its purpose.")]
        public virtual string Description { get; set; } = "";

        /***************************************************/
    }
}
