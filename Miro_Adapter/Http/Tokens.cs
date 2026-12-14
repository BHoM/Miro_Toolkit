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

namespace BH.Adapter.Miro
{
    public partial class MiroAdapter : BHoMAdapter
    {
        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        // Tokens are always read from the user environment, never the process environment:
        // a running process only sees its start-up snapshot, so it would miss a refresh made since.
        private static string ReadToken(string variable)
        {
            if (string.IsNullOrWhiteSpace(variable))
                return "";

            string value = Environment.GetEnvironmentVariable(variable.Trim(), EnvironmentVariableTarget.User);
            return value?.Trim() ?? "";
        }

        /***************************************************/

        // Each write takes about 0.7 s, as Windows notifies all open windows, so only call this when the tokens change.
        // The refresh token is written first: once Miro has issued it, the previous one no longer works.
        private void WriteTokens(string accessToken, string refreshToken)
        {
            Environment.SetEnvironmentVariable(m_Settings.RefreshTokenVariable.Trim(), refreshToken, EnvironmentVariableTarget.User);
            Environment.SetEnvironmentVariable(m_Settings.AccessTokenVariable.Trim(), accessToken, EnvironmentVariableTarget.User);
        }

        /***************************************************/

        private static string TokenSetupHint(MiroSettings settings)
        {
            return "Set the tokens once in PowerShell, then try again:\n" +
                $"[Environment]::SetEnvironmentVariable('{settings.AccessTokenVariable}', '<access token>', 'User')\n" +
                $"[Environment]::SetEnvironmentVariable('{settings.RefreshTokenVariable}', '<refresh token>', 'User')";
        }

        /***************************************************/
    }
}
