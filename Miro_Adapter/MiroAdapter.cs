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
using BH.Engine.Adapters.Miro;
using BH.oM.Adapter;
using BH.oM.Adapters.Miro;
using BH.oM.Adapters.Miro.Fragments;
using BH.oM.Base.Attributes;
using System;
using System.ComponentModel;
using System.Net.Http;

namespace BH.Adapter.Miro
{
    [Description("Adapter for a single Miro board. Push and pull sticky notes, shapes and text on the board given by its URL, \n" +
        "using the Miro REST API v2.")]
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Constructors                              ****/
        /***************************************************/

        [Description("Adapter for a single Miro board. Push and pull sticky notes, shapes and text on the board given by its URL.")]
        [Input("boardUrl", "URL of the Miro board, e.g. https://miro.com/app/board/uXjVEDUVwWU=/. The board id alone is also accepted.")]
        [Input("settings", "Miro credentials: client id and secret, and the names of the user environment variables holding the tokens.")]
        [Input("active", "Set to true to connect to the board.")]
        [Output("adapter", "Adapter connected to the Miro board.")]
        public MiroAdapter(string boardUrl = "", MiroSettings settings = null, bool active = false)
        {
            AdapterIdFragmentType = typeof(MiroId);
            m_AdapterSettings.DefaultPushType = PushType.CreateOnly;

            if (!active)
                return;

            if (settings == null)
            {
                BH.Engine.Base.Compute.RecordError("MiroSettings are required to connect to Miro. Create them with Create.MiroSettings.");
                return;
            }

            if (string.IsNullOrWhiteSpace(settings.ClientId) || string.IsNullOrWhiteSpace(settings.ClientSecret))
            {
                BH.Engine.Base.Compute.RecordError("The MiroSettings need the client id and client secret of the Miro app, from its App Credentials in the Miro app settings.");
                return;
            }

            if (string.IsNullOrWhiteSpace(settings.AccessTokenVariable) || string.IsNullOrWhiteSpace(settings.RefreshTokenVariable))
            {
                BH.Engine.Base.Compute.RecordError("The MiroSettings need the names of the user environment variables holding the access and refresh tokens.");
                return;
            }

            m_Settings = settings;

            m_BoardId = boardUrl.BoardId();
            if (string.IsNullOrEmpty(m_BoardId))
                return;

            m_AccessToken = ReadToken(settings.AccessTokenVariable);
            if (string.IsNullOrEmpty(m_AccessToken))
            {
                BH.Engine.Base.Compute.RecordError($"No Miro access token was found in the user environment variable '{settings.AccessTokenVariable}'.\n" +
                    TokenSetupHint(settings));
                return;
            }

            // One call proves both the credentials and the access to the board. It may refresh the tokens.
            string response = SendRequest(HttpMethod.Get, BoardPath());
            m_Connected = response != null && response.BoardFromMiro() != null;
        }

        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // Path of the connected board. The id is URL-encoded, so '=' becomes '%3D'.
        private string BoardPath()
        {
            return "/boards/" + Uri.EscapeDataString(m_BoardId);
        }

        /***************************************************/

        private bool CheckConnected()
        {
            if (!m_Connected)
                BH.Engine.Base.Compute.RecordError("Adapter is not connected. Set active to true and check the errors from the adapter component.");
            return m_Connected;
        }

        /***************************************************/
        /**** Private Fields                            ****/
        /***************************************************/

        private const string m_ApiUrl = "https://api.miro.com/v2";
        private const string m_TokenUrl = "https://api.miro.com/v1/oauth/token";
        private static readonly HttpClient m_Client = CreateClient();

        private MiroSettings m_Settings = null;
        private string m_BoardId = "";
        private string m_AccessToken = "";
        private bool m_Connected = false;

        /***************************************************/
    }
}
