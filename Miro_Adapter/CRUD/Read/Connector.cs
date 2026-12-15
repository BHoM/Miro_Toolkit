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

        // Reads every connector on the board. Miro does not list connectors with the other items.
        private List<MiroConnector> ReadConnectors()
        {
            return ReadPages(BoardPath() + "/connectors", new Dictionary<string, string>())
                .SelectMany(page => page.ConnectorsFromMiro(m_BoardId))
                .ToList();
        }

        /***************************************************/

        private List<MiroConnector> ReadConnectors(List<string> connectorIds)
        {
            List<MiroConnector> connectors = new List<MiroConnector>();
            foreach (string connectorId in connectorIds)
            {
                string response = SendRequest(HttpMethod.Get, BoardPath() + "/connectors/" + Uri.EscapeDataString(connectorId), null, null,
                    $"Miro connector {connectorId} was not found on the board. It may have been removed.");
                MiroConnector connector = response?.ConnectorFromMiro(m_BoardId);
                if (connector != null)
                    connectors.Add(connector);
            }
            return connectors;
        }

        /***************************************************/
    }
}
