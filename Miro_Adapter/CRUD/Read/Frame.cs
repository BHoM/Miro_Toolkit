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
using System.Collections.Generic;
using System.Linq;

namespace BH.Adapter.Miro
{
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Private Methods - Read                    ****/
        /***************************************************/

        // Reads every frame with its contents. The board's items are read once and grouped by frame.
        private List<MiroFrame> ReadFrames()
        {
            List<ItemRecord> records = ReadItemRecords(new Dictionary<string, string>());
            List<MiroFrame> frames = Frames(records);
            if (frames.Count == 0)
                return frames;

            ILookup<string, ItemRecord> recordsByFrame = records.ToLookup(r => r.ParentId);
            FillFrames(frames, frames.Select(f => recordsByFrame[ItemId(f)].ToList()).ToList());
            return frames;
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // Fills frames read by id, asking Miro for the items of each one.
        private void FillFrames(List<MiroFrame> frames)
        {
            if (frames.Count == 0)
                return;

            FillFrames(frames, frames.Select(f => ReadItemRecords(new Dictionary<string, string> { ["parent_item_id"] = ItemId(f) })).ToList());
        }

        /***************************************************/

        // Adds the items and connectors to each frame. The contents are in the same order as the frames.
        // A connector belongs to a frame when both of its ends are in that frame, including ends on items not modelled in the BHoM.
        private void FillFrames(List<MiroFrame> frames, List<List<ItemRecord>> contents)
        {
            List<MiroConnector> connectors = ReadConnectors();
            HashSet<string> crossingIds = new HashSet<string>();

            for (int i = 0; i < frames.Count; i++)
            {
                MiroFrame frame = frames[i];
                List<ItemRecord> records = contents[i];

                PlaceOnBoard(records, new List<MiroFrame> { frame });
                frame.Items = records.Where(r => r.Item != null).Select(r => r.Item).ToList();

                HashSet<string> ids = new HashSet<string>(records.Select(r => r.Id));
                frame.Connectors = connectors.Where(c => ids.Contains(c.Start) && ids.Contains(c.End)).ToList();
                crossingIds.UnionWith(connectors.Where(c => ids.Contains(c.Start) != ids.Contains(c.End)).Select(c => ItemId(c)));
            }

            ReportNotConverted(contents.SelectMany(c => c).ToList(), true);

            if (crossingIds.Count > 0)
                BH.Engine.Base.Compute.RecordWarning($"{crossingIds.Count} connector(s) have only one end inside a pulled frame, so they were left out of it. Pull the type MiroConnector to read them.");
        }

        /***************************************************/
    }
}
