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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace BH.Adapter.Miro
{
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // Sends a request to the Miro REST API v2 and returns the response body, or null on failure.
        // On a 401 the tokens are refreshed and the request is sent once more.
        // Error messages give the method, path and status, never a token.
        private string SendRequest(HttpMethod method, string path, string jsonBody = null, Dictionary<string, string> query = null)
        {
            string url = m_ApiUrl + path + QueryString(query);
            bool retried = false;

            while (true)
            {
                int status;
                string reason;
                string content;

                try
                {
                    using (HttpRequestMessage request = new HttpRequestMessage(method, url))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", m_AccessToken);
                        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (jsonBody != null)
                            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        using (HttpResponseMessage response = m_Client.SendAsync(request).ConfigureAwait(false).GetAwaiter().GetResult())
                        {
                            status = (int)response.StatusCode;
                            reason = response.ReasonPhrase;
                            content = response.Content == null ? "" : response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
                        }
                    }
                }
                catch (Exception e)
                {
                    BH.Engine.Base.Compute.RecordError($"Miro request {method} {path} failed: {InnermostMessage(e)}");
                    return null;
                }

                if (status >= 200 && status < 300)
                    return content ?? "";

                if (status == 401 && !retried)
                {
                    retried = true;
                    if (RefreshTokens())
                        continue;
                }

                BH.Engine.Base.Compute.RecordError($"Miro request {method} {path} returned {status} {reason}. {StatusHint(status)}\n" +
                    $"Miro response: {Truncate(content)}");
                return null;
            }
        }

        /***************************************************/

        private static HttpClient CreateClient()
        {
            // .NET Framework hosts (Rhino 7, Excel) may not enable TLS 1.2 by default.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            return new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        }

        /***************************************************/

        private static string QueryString(Dictionary<string, string> query)
        {
            if (query == null || query.Count == 0)
                return "";

            return "?" + string.Join("&", query
                .Where(kvp => !string.IsNullOrEmpty(kvp.Value))
                .Select(kvp => Uri.EscapeDataString(kvp.Key) + "=" + Uri.EscapeDataString(kvp.Value)));
        }

        /***************************************************/

        private static string StatusHint(int status)
        {
            switch (status)
            {
                case 400: return "The request was rejected; see the response for the offending field.";
                case 401: return "The token is invalid and refreshing failed. Reinstall the app and update the environment variables.";
                case 403: return "Missing boards:read/boards:write scope, or the board is not in the team the app is installed on.";
                case 404: return "Board or item not found, or not visible to the app's team.";
                case 429: return "Rate limit reached. Wait a minute and retry.";
                default: return "";
            }
        }

        /***************************************************/

        private static string InnermostMessage(Exception e)
        {
            while (e.InnerException != null)
                e = e.InnerException;
            return e.Message;
        }

        /***************************************************/

        private static string Truncate(string text, int maxLength = 1000)
        {
            if (string.IsNullOrEmpty(text))
                return "(empty)";
            return text.Length <= maxLength ? text : text.Substring(0, maxLength) + "...";
        }

        /***************************************************/
    }
}
