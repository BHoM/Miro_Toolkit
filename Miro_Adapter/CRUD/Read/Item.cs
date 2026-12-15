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
using BH.oM.Adapters.Miro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace BH.Adapter.Miro
{
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Private Methods - Read                    ****/
        /***************************************************/

        // Reads every item of the requested type on the board, following Miro's cursor paging.
        private List<MiroItem> ReadItems(Type type, MiroConfig config)
        {
            Dictionary<string, string> query = new Dictionary<string, string> { ["limit"] = m_PageSize.ToString() };

            MiroItemType itemType = config.ItemType != MiroItemType.All ? config.ItemType : ItemType(type);
            if (itemType != MiroItemType.All)
                query["type"] = ItemTypeToString(itemType);

            List<MiroItem> items = new List<MiroItem>();
            List<string> skippedTypes = new List<string>();

            // A bounded loop: a board with more than m_MaxPages pages is reported rather than read without limit.
            for (int page = 0; page < m_MaxPages; page++)
            {
                string response = SendRequest(HttpMethod.Get, BoardPath() + "/items", null, query);
                if (response == null)
                    return items;

                string cursor;
                List<string> skipped;
                items.AddRange(response.ItemsFromMiro(m_BoardId, out cursor, out skipped).Where(item => type.IsInstanceOfType(item)));
                skippedTypes.AddRange(skipped);

                if (string.IsNullOrEmpty(cursor))
                {
                    ReportSkippedTypes(skippedTypes);
                    return items;
                }

                query["cursor"] = cursor;
            }

            ReportSkippedTypes(skippedTypes);
            BH.Engine.Base.Compute.RecordWarning($"Pull stopped after {m_MaxPages} pages ({m_MaxPages * m_PageSize} items). The board has more items, which were not read.");
            return items;
        }

        /***************************************************/

        // Reads the items with the given Miro ids, keeping those of the requested type.
        private List<MiroItem> ReadItems(Type type, List<string> itemIds)
        {
            List<MiroItem> items = new List<MiroItem>();
            foreach (string itemId in itemIds)
            {
                string response = SendRequest(HttpMethod.Get, BoardPath() + "/items/" + Uri.EscapeDataString(itemId), null, null,
                    $"Miro item {itemId} was not found on the board. It may have been removed.");
                MiroItem item = response?.ItemFromMiro(m_BoardId);
                if (item != null && type.IsInstanceOfType(item))
                    items.Add(item);
            }
            return items;
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        private static void ReportSkippedTypes(List<string> skippedTypes)
        {
            if (skippedTypes.Count == 0)
                return;

            string summary = string.Join(", ", skippedTypes.GroupBy(t => t).Select(g => $"{g.Key} ({g.Count()})"));
            BH.Engine.Base.Compute.RecordNote($"{skippedTypes.Count} item(s) were skipped because their types are not modelled in the BHoM: {summary}. Only sticky notes, shapes and text are converted.");
        }

        /***************************************************/

        private static MiroItemType ItemType(Type type)
        {
            if (type == typeof(MiroStickyNote))
                return MiroItemType.StickyNote;
            if (type == typeof(MiroShape))
                return MiroItemType.Shape;
            if (type == typeof(MiroText))
                return MiroItemType.Text;
            return MiroItemType.All;
        }

        /***************************************************/

        private static string ItemTypeToString(MiroItemType type)
        {
            switch (type)
            {
                case MiroItemType.Text:       return "text";
                case MiroItemType.Shape:      return "shape";
                case MiroItemType.StickyNote: return "sticky_note";
                case MiroItemType.Image:      return "image";
                case MiroItemType.Document:   return "document";
                case MiroItemType.Card:       return "card";
                case MiroItemType.AppCard:    return "app_card";
                case MiroItemType.Preview:    return "preview";
                case MiroItemType.Frame:      return "frame";
                case MiroItemType.Embed:      return "embed";
                default:                      return "";
            }
        }

        /***************************************************/
        /**** Private Fields                            ****/
        /***************************************************/

        private const int m_PageSize = 50;
        private const int m_MaxPages = 200;

        /***************************************************/
    }
}
