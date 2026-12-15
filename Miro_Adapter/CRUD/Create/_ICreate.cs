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
using BH.Engine.Adapter;
using BH.oM.Adapter;
using BH.oM.Adapters.Miro;
using BH.oM.Adapters.Miro.Fragments;
using BH.oM.Base;
using System.Collections.Generic;
using System.Net.Http;

namespace BH.Adapter.Miro
{
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Adapter overload method                   ****/
        /***************************************************/

        protected override bool ICreate<T>(IEnumerable<T> objects, ActionConfig actionConfig = null)
        {
            if (!CheckConnected())
                return false;

            bool success = true;
            foreach (T obj in objects)
            {
                if (obj == null)
                {
                    BH.Engine.Base.Compute.RecordError("Cannot push a null object to Miro.");
                    success = false;
                    continue;
                }

                success &= Create(obj as dynamic);
            }
            return success;
        }

        /***************************************************/

        protected bool Create(IBHoMObject obj)
        {
            BH.Engine.Base.Compute.RecordError($"No specific Create method is implemented in the Miro adapter for objects of type '{obj?.GetType().Name}'. \n" +
                "Supported types are: MiroStickyNote, MiroShape, MiroText.");
            return false;
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // Posts an item to the connected board and attaches the MiroId from Miro's response to the pushed object.
        private bool CreateItem(MiroItem item, string json, string endpoint)
        {
            string response = SendRequest(HttpMethod.Post, BoardPath() + "/" + endpoint, json);
            if (response == null)
                return false;

            MiroItem created = response.ItemFromMiro(m_BoardId);
            MiroId id = created == null ? null : BH.Engine.Base.Query.FindFragment<MiroId>(created);
            if (id == null || string.IsNullOrEmpty(id.Id as string))
            {
                BH.Engine.Base.Compute.RecordError($"Miro created the {item.GetType().Name} but its response had no item id, so no MiroId could be attached.");
                return false;
            }

            item.SetAdapterId(id);
            return true;
        }

        /***************************************************/
    }
}
