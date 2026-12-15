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
using System.Threading;
using System.Threading.Tasks;

namespace BH.Adapter.Miro
{
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // Sends a request to the Miro REST API v2 and returns the response body, or null on failure.
        // On a 401 the tokens are refreshed and the request is sent a second time, once only.
        // Error messages give the method, path and status, never a token.
        // When notFoundWarning is given, a 404 records that warning instead of an error.
        private string SendRequest(HttpMethod method, string path, string jsonBody = null, Dictionary<string, string> query = null, string notFoundWarning = null)
        {
            string url = m_ApiUrl + path + QueryString(query);

            int status;
            string reason;
            string content;
            if (!Send(method, url, path, jsonBody, out status, out reason, out content))
                return null;

            if (status == 401 && RefreshTokens())
            {
                if (!Send(method, url, path, jsonBody, out status, out reason, out content))
                    return null;
            }

            if (status >= 200 && status < 300)
                return content;

            if (status == 404 && notFoundWarning != null)
            {
                BH.Engine.Base.Compute.RecordWarning(notFoundWarning);
                return null;
            }

            BH.Engine.Base.Compute.RecordError($"Miro request {method} {path} returned {status} {reason}. {StatusHint(status)}\n" +
                $"Miro response: {Truncate(content)}");
            return null;
        }

        /***************************************************/

        // Sends one request. Returns false, with an error recorded, if no response came back.
        private bool Send(HttpMethod method, string url, string path, string jsonBody, out int status, out string reason, out string content)
        {
            status = 0;
            reason = "";
            content = "";
            string error;

            using (HttpRequestMessage request = new HttpRequestMessage(method, url))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", m_AccessToken);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                if (jsonBody != null)
                    request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response;
                if (!WaitForTask(m_Client.SendAsync(request), out response, out error))
                {
                    BH.Engine.Base.Compute.RecordError($"Miro request {method} {path} failed: {error}");
                    return false;
                }

                using (response)
                {
                    status = (int)response.StatusCode;
                    reason = response.ReasonPhrase;
                    if (response.Content != null && !WaitForTask(response.Content.ReadAsStringAsync(), out content, out error))
                    {
                        BH.Engine.Base.Compute.RecordError($"Miro request {method} {path} returned {status} {reason}, but the response could not be read: {error}");
                        return false;
                    }
                }
            }

            content = content ?? "";
            return true;
        }

        /***************************************************/

        // Waits for a task without letting its exception propagate: a network failure or timeout
        // is read from the task's state instead of being thrown into the host application.
        private static bool WaitForTask<T>(Task<T> task, out T result, out string error)
        {
            // The continuation never faults, so waiting on it cannot throw.
            task.ContinueWith(t => { }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default).Wait();

            result = default(T);
            if (task.IsFaulted)
            {
                error = task.Exception?.GetBaseException().Message ?? "unknown error";
                return false;
            }

            if (task.IsCanceled)
            {
                error = $"no response within {m_Client.Timeout.TotalSeconds} seconds.";
                return false;
            }

            result = task.Result;
            error = "";
            return true;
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

        private static string Truncate(string text, int maxLength = 1000)
        {
            if (string.IsNullOrEmpty(text))
                return "(empty)";
            return text.Length <= maxLength ? text : text.Substring(0, maxLength) + "...";
        }

        /***************************************************/
    }
}
