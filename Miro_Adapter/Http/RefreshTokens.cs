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
using BH.oM.Base;
using System.Collections.Generic;
using System.Net.Http;

namespace BH.Adapter.Miro
{
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // Gets a new access token. Returns true when a usable token is in m_AccessToken.
        private bool RefreshTokens()
        {
            // Another Rhino or Excel session may have refreshed already: adopt its token rather than spending a refresh token.
            string storedAccessToken = ReadToken(m_Settings.AccessTokenVariable);
            if (!string.IsNullOrEmpty(storedAccessToken) && storedAccessToken != m_AccessToken)
            {
                m_AccessToken = storedAccessToken;
                BH.Engine.Base.Compute.RecordNote("Using the Miro access token refreshed by another session.");
                return true;
            }

            string refreshToken = ReadToken(m_Settings.RefreshTokenVariable);
            if (string.IsNullOrEmpty(refreshToken))
            {
                BH.Engine.Base.Compute.RecordError($"The Miro access token has expired and no refresh token was found in the user environment variable '{m_Settings.RefreshTokenVariable}'.\n" +
                    TokenSetupHint(m_Settings));
                return false;
            }

            // The parameters go in a form body, never in the URL.
            Dictionary<string, string> form = new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = m_Settings.ClientId,
                ["client_secret"] = m_Settings.ClientSecret,
                ["refresh_token"] = refreshToken
            };

            int status = 0;
            string content = "";
            string error;
            using (FormUrlEncodedContent body = new FormUrlEncodedContent(form))
            {
                HttpResponseMessage response;
                if (!WaitForTask(m_Client.PostAsync(m_TokenUrl, body), out response, out error))
                {
                    BH.Engine.Base.Compute.RecordError($"Refreshing the Miro access token failed: {error}");
                    return false;
                }

                using (response)
                {
                    status = (int)response.StatusCode;
                    if (response.Content != null && !WaitForTask(response.Content.ReadAsStringAsync(), out content, out error))
                    {
                        BH.Engine.Base.Compute.RecordError($"Refreshing the Miro access token failed: the response could not be read: {error}");
                        return false;
                    }
                }
            }

            string newAccessToken = null;
            string newRefreshToken = null;
            if (status >= 200 && status < 300 && !string.IsNullOrWhiteSpace(content))
            {
                // Invalid JSON gives null, with an error recorded by the Serialiser.
                CustomObject json = BH.Engine.Serialiser.Convert.FromJson(content) as CustomObject;
                if (json?.CustomData != null)
                {
                    object value;
                    if (json.CustomData.TryGetValue("access_token", out value))
                        newAccessToken = value as string;
                    if (json.CustomData.TryGetValue("refresh_token", out value))
                        newRefreshToken = value as string;
                }
            }

            if (string.IsNullOrEmpty(newAccessToken) || string.IsNullOrEmpty(newRefreshToken))
            {
                // Miro's response is shown only for a failed status: a successful one holds tokens.
                string detail = status >= 200 && status < 300 ? "The response did not contain both tokens." : $"Miro response: {Truncate(content)}";
                BH.Engine.Base.Compute.RecordError($"Refreshing the Miro access token failed (status {status}). " +
                    "The refresh token may have expired (after 60 days) or been used already. " +
                    "Reinstall the Miro app on the team, then update the environment variables with the new tokens.\n" +
                    detail + "\n" + TokenSetupHint(m_Settings));
                return false;
            }

            // Save straight away: the old refresh token stopped working as soon as Miro issued the new one.
            WriteTokens(newAccessToken, newRefreshToken);
            m_AccessToken = newAccessToken;
            BH.Engine.Base.Compute.RecordNote("Miro access token refreshed; new tokens saved to the user environment variables.");
            return true;
        }

        /***************************************************/
    }
}
