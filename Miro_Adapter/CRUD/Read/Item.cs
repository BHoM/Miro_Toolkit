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
using BH.oM.Adapters.Miro.Fragments;
using BH.oM.Base;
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

        // Reads every item of the requested type on the board. Frames are left out, even when every MiroItem is asked for:
        // Remove by type deletes what this method returns, so it must never return a frame.
        private List<MiroItem> ReadItems(Type type, MiroConfig config)
        {
            Dictionary<string, string> query = new Dictionary<string, string>();

            MiroItemType itemType = config.ItemType != MiroItemType.All ? config.ItemType : ItemType(type);
            if (itemType != MiroItemType.All)
                query["type"] = ItemTypeToString(itemType);

            List<ItemRecord> records = ReadItemRecords(query);
            List<ItemRecord> wanted = records.Where(r => !(r.Item is MiroFrame) && type.IsInstanceOfType(r.Item)).ToList();

            // A read of every type already holds the frames, which saves reading them again.
            PlaceOnBoard(wanted, itemType == MiroItemType.All ? Frames(records) : null);

            ReportNotConverted(records, false);
            return wanted.Select(r => r.Item).ToList();
        }

        /***************************************************/

        // Reads the items with the given Miro ids, keeping those of the requested type. Frames are returned with their contents.
        private List<MiroItem> ReadItems(Type type, List<string> itemIds)
        {
            List<ItemRecord> records = new List<ItemRecord>();
            foreach (string itemId in itemIds)
            {
                string response = SendRequest(HttpMethod.Get, BoardPath() + "/items/" + Uri.EscapeDataString(itemId), null, null,
                    $"Miro item {itemId} was not found on the board. It may have been removed.");
                ItemRecord record = response?.ItemRecordFromMiro(m_BoardId);
                if (record != null)
                    records.Add(record);
            }

            List<ItemRecord> wanted = records.Where(r => type.IsInstanceOfType(r.Item)).ToList();
            PlaceOnBoard(wanted, null);
            ReportNotConverted(records, true);
            FillFrames(Frames(wanted));

            return wanted.Select(r => r.Item).ToList();
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        private List<ItemRecord> ReadItemRecords(Dictionary<string, string> query)
        {
            return ReadPages(BoardPath() + "/items", query).SelectMany(page => page.ItemRecordsFromMiro(m_BoardId)).ToList();
        }

        /***************************************************/

        // Reads every page of a list on the board, following Miro's cursor paging. If a page fails, the pages before it are returned.
        private List<string> ReadPages(string path, Dictionary<string, string> query)
        {
            List<string> pages = new List<string>();
            query["limit"] = m_PageSize.ToString();

            // A bounded loop: a board with more than m_MaxPages pages is reported rather than read without limit.
            for (int page = 0; page < m_MaxPages; page++)
            {
                string response = SendRequest(HttpMethod.Get, path, null, query);
                if (response == null)
                    return pages;

                pages.Add(response);

                string cursor = response.CursorFromMiro();
                if (string.IsNullOrEmpty(cursor))
                    return pages;

                query["cursor"] = cursor;
            }

            BH.Engine.Base.Compute.RecordWarning($"Pull stopped after {m_MaxPages} pages ({m_MaxPages * m_PageSize} items). The board has more items, which were not read.");
            return pages;
        }

        /***************************************************/

        // Moves items that Miro placed relative to a frame to their positions on the board. Give null frames to read them from the board when needed.
        private void PlaceOnBoard(List<ItemRecord> records, List<MiroFrame> frames)
        {
            List<ItemRecord> relative = records.Where(r => r.IsFrameRelative && r.Item != null).ToList();
            if (relative.Count == 0)
                return;

            if (frames == null)
                frames = Frames(ReadItemRecords(new Dictionary<string, string> { ["type"] = ItemTypeToString(MiroItemType.Frame) }));

            int notPlaced = 0;
            foreach (ItemRecord record in relative)
            {
                MiroFrame frame = frames.FirstOrDefault(f => ItemId(f) == record.ParentId);
                if (frame == null)
                    notPlaced++;
                else
                    record.Item.MoveFromFrameToBoard(frame);
            }

            if (notPlaced > 0)
                BH.Engine.Base.Compute.RecordWarning($"{notPlaced} item(s) are inside a frame that could not be read, so their positions are measured from the frame's top-left corner, not on the board.");
        }

        /***************************************************/

        private static List<MiroFrame> Frames(IEnumerable<ItemRecord> records)
        {
            return records.Select(r => r.Item).OfType<MiroFrame>().ToList();
        }

        /***************************************************/

        private static string ItemId(IBHoMObject item)
        {
            return BH.Engine.Base.Query.FindFragment<MiroId>(item)?.Id?.ToString() ?? "";
        }

        /***************************************************/

        // Reports, once per Pull, the items that were skipped and the shapes that were read with the wrong outline.
        private static void ReportNotConverted(List<ItemRecord> records, bool framesConverted)
        {
            List<string> skipped = records.Where(r => r.Item == null || (r.Item is MiroFrame && !framesConverted)).Select(r => r.Type).ToList();
            if (skipped.Count > 0)
                BH.Engine.Base.Compute.RecordNote($"{skipped.Count} item(s) were skipped: {CountByName(skipped)}. Only sticky notes, shapes and text are converted." +
                    (skipped.Contains("frame") ? " Pull the type MiroFrame to read frames." : ""));

            List<string> unknownShapes = records.Where(r => r.UnknownShape != "").Select(r => r.UnknownShape).ToList();
            if (unknownShapes.Count > 0)
                BH.Engine.Base.Compute.RecordNote($"{unknownShapes.Count} shape(s) were read as Rectangle because their outlines are not modelled in the BHoM: {CountByName(unknownShapes)}.");
        }

        /***************************************************/

        private static string CountByName(List<string> names)
        {
            return string.Join(", ", names.GroupBy(n => n).Select(g => $"{g.Key} ({g.Count()})"));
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
