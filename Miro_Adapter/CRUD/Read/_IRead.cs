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

using BH.Adapter;
using BH.oM.Adapter;
using BH.oM.Adapters.Miro;
using BH.oM.Adapters.Miro.Requests;
using BH.oM.Base;
using BH.oM.Data.Requests;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace BH.Adapter.Miro
{
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Adapter overload method                   ****/
        /***************************************************/

        protected override IEnumerable<IBHoMObject> IRead(Type type, IList ids, ActionConfig actionConfig = null)
        {
            if (!CheckConnected())
                return new List<IBHoMObject>();

            if (type == typeof(MiroBoard))
                return ReadBoard();

            List<string> itemIds = ids == null
                ? new List<string>()
                : ids.Cast<object>().Select(id => id?.ToString()).Where(id => !string.IsNullOrWhiteSpace(id)).ToList();

            if (type == typeof(MiroConnector))
                return itemIds.Count > 0 ? ReadConnectors(itemIds) : ReadConnectors();

            if (type != null && typeof(MiroItem).IsAssignableFrom(type))
            {
                if (itemIds.Count > 0)
                    return ReadItems(type, itemIds);

                if (type == typeof(MiroFrame))
                    return ReadFrames();

                return ReadItems(type, actionConfig as MiroConfig ?? new MiroConfig());
            }

            BH.Engine.Base.Compute.RecordError($"Pull is not implemented in the Miro adapter for type '{type?.Name}'. \n" +
                "Supported types are: MiroBoard, MiroItem, MiroStickyNote, MiroShape, MiroText, MiroFrame, MiroConnector.");
            return new List<IBHoMObject>();
        }

        /***************************************************/

        // Pull with a MiroIdRequest or a MiroFrameRequest arrives here, at the IRequest fallback of the base adapter.
        protected override IEnumerable<IBHoMObject> Read(IRequest request, ActionConfig actionConfig = null)
        {
            MiroIdRequest idRequest = request as MiroIdRequest;
            MiroFrameRequest frameRequest = request as MiroFrameRequest;
            if (idRequest == null && frameRequest == null)
                return base.Read(request, actionConfig);

            if (!CheckConnected())
                return new List<IBHoMObject>();

            if (frameRequest != null)
                return ReadFrames(frameRequest.FrameName);

            // An empty list must not fall through to "read everything".
            if (idRequest.ItemIds == null || idRequest.ItemIds.Count == 0)
            {
                BH.Engine.Base.Compute.RecordWarning("The MiroIdRequest has no item ids, so nothing was pulled.");
                return new List<IBHoMObject>();
            }

            return ReadItems(typeof(MiroItem), idRequest.ItemIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToList());
        }

        /***************************************************/
    }
}
