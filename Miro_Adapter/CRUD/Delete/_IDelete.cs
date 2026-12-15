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

            // The base adapter passes null to mean "every object of this type". On a shared board that is too destructive, so it is refused.
            if (ids == null)
            {
                BH.Engine.Base.Compute.RecordError("Removing every item of a type from a Miro board is not supported. Remove items by their MiroId instead.");
                return 0;
            }

            int deletedCount = 0;
            foreach (string id in FlattenIds(ids))
            {
                if (DeleteItem(id))
                    deletedCount++;
            }
            return deletedCount;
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
