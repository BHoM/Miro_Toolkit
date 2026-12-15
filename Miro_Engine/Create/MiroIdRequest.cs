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

using BH.oM.Adapters.Miro.Fragments;
using BH.oM.Adapters.Miro.Requests;
using BH.oM.Base;
using BH.oM.Base.Attributes;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace BH.Engine.Adapters.Miro
{
    public static partial class Create
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [Description("Creates a MiroIdRequest that selects the given objects on the Miro board, using the MiroId of each object. \n" +
            "Objects get a MiroId when they are pushed to, or pulled from, a Miro board. Use the request with Remove or Pull.")]
        [Input("objects", "Objects pushed to or pulled from a Miro board. Objects without a MiroId are left out, with a warning.")]
        [Output("request", "MiroIdRequest selecting the objects' Miro items.")]
        public static MiroIdRequest MiroIdRequest(List<IBHoMObject> objects)
        {
            if (objects == null)
            {
                Engine.Base.Compute.RecordError("Cannot create a MiroIdRequest from a null list of objects.");
                return null;
            }

            List<string> ids = new List<string>();
            int missing = 0;
            foreach (IBHoMObject obj in objects)
            {
                MiroId miroId = obj == null ? null : Engine.Base.Query.FindFragment<MiroId>(obj);
                string id = miroId?.Id?.ToString();
                if (string.IsNullOrWhiteSpace(id))
                    missing++;
                else
                    ids.Add(id);
            }

            if (missing > 0)
                Engine.Base.Compute.RecordWarning($"{missing} object(s) have no MiroId and were left out of the request. Only objects pushed to or pulled from Miro have one.");

            return new MiroIdRequest { ItemIds = ids.Distinct().ToList() };
        }

        /***************************************************/

        [Description("Creates a MiroIdRequest that selects items on the Miro board by their Miro ids. Use the request with Remove or Pull.")]
        [Input("itemIds", "Miro ids of the items.")]
        [Output("request", "MiroIdRequest selecting the items.")]
        public static MiroIdRequest MiroIdRequest(List<string> itemIds)
        {
            if (itemIds == null)
            {
                Engine.Base.Compute.RecordError("Cannot create a MiroIdRequest from a null list of ids.");
                return null;
            }

            return new MiroIdRequest { ItemIds = itemIds.Where(id => !string.IsNullOrWhiteSpace(id)).Select(id => id.Trim()).Distinct().ToList() };
        }

        /***************************************************/
    }
}
