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
using BH.oM.Adapters.Miro.Fragments;
using BH.oM.Adapters.Miro.Requests;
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

        // Remove with a FilterRequest reaches here through the base Delete(Type, tag). An empty tag gives null ids,
        // meaning every item of the type: those items are read from the board first, then deleted by their MiroId.
        protected override int IDelete(Type type, IEnumerable<object> ids, ActionConfig actionConfig = null)
        {
            if (!CheckConnected())
                return 0;

            if (type == null || !typeof(MiroItem).IsAssignableFrom(type))
            {
                BH.Engine.Base.Compute.RecordError($"Remove is not implemented in the Miro adapter for type '{type?.Name}'. \n" +
                    "Supported types are: MiroItem, MiroStickyNote, MiroShape, MiroText.");
                return 0;
            }

            // Removing every frame on a board is too easy to do by accident, so frames are removed by id only.
            if (ids == null && type == typeof(MiroFrame))
            {
                BH.Engine.Base.Compute.RecordError("Frames cannot be removed by type. Use a MiroIdRequest with the ids of the frames to remove.");
                return 0;
            }

            List<string> itemIds;
            if (ids == null)
            {
                // Only sticky notes, shapes and text are read, so other items on the board (images, frames, ...) are never removed.
                itemIds = ReadItems(type, new MiroConfig())
                    .Select(item => BH.Engine.Base.Query.FindFragment<MiroId>(item)?.Id?.ToString())
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .ToList();
            }
            else
                itemIds = FlattenIds(ids).ToList();

            int deletedCount = 0;
            foreach (string id in itemIds)
            {
                if (DeleteItem(id))
                    deletedCount++;
            }

            if (ids == null)
                BH.Engine.Base.Compute.RecordNote($"Removed {deletedCount} of {itemIds.Count} {type.Name} item(s) from the board.");

            return deletedCount;
        }

        /***************************************************/

        // The base Remove dispatches only to the overloads BHoMAdapter declares, so a MiroIdRequest arrives here, at the IRequest fallback.
        protected override int Delete(IRequest request, ActionConfig actionConfig = null)
        {
            MiroIdRequest idRequest = request as MiroIdRequest;
            if (idRequest == null)
                return base.Delete(request, actionConfig);

            if (idRequest.ItemIds == null || idRequest.ItemIds.Count == 0)
            {
                BH.Engine.Base.Compute.RecordWarning("The MiroIdRequest has no item ids, so nothing was removed.");
                return 0;
            }

            return IDelete(typeof(MiroItem), idRequest.ItemIds.Cast<object>(), actionConfig);
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // AdapterIds returns a list when an object has several ids, so lists are flattened.
        private static IEnumerable<string> FlattenIds(IEnumerable<object> ids)
        {
            foreach (object id in ids)
            {
                IEnumerable list = id as IEnumerable;
                IEnumerable<object> values = id is string || list == null ? new List<object> { id } : list.Cast<object>();
                foreach (object value in values)
                {
                    string text = value?.ToString();
                    if (!string.IsNullOrWhiteSpace(text))
                        yield return text;
                }
            }
        }

        /***************************************************/
    }
}
