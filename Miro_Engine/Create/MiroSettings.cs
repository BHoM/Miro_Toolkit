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

using BH.oM.Adapters.Miro;
using BH.oM.Base.Attributes;
using System.ComponentModel;

namespace BH.Engine.Adapters.Miro
{
    public static partial class Create
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [Description("Creates the MiroSettings used by the MiroAdapter. The client id and secret identify the Miro app. \n" +
            "The access and refresh tokens are not entered here: they are read from, and written back to, the named user environment variables.")]
        [Input("clientId", "Client ID of the Miro app, from its App Credentials in the Miro app settings.")]
        [Input("clientSecret", "Client secret of the Miro app. Required to refresh expired access tokens.")]
        [Input("accessTokenVariable", "Name of the user environment variable holding the current access token.")]
        [Input("refreshTokenVariable", "Name of the user environment variable holding the current refresh token. Updated by the adapter after every refresh.")]
        [Output("settings", "MiroSettings to pass to the MiroAdapter.")]
        public static MiroSettings MiroSettings(
            string clientId,
            string clientSecret,
            string accessTokenVariable = "MIRO_ACCESS_TOKEN",
            string refreshTokenVariable = "MIRO_REFRESH_TOKEN")
        {
            return new MiroSettings
            {
                ClientId = clientId?.Trim() ?? "",
                ClientSecret = clientSecret?.Trim() ?? "",
                AccessTokenVariable = string.IsNullOrWhiteSpace(accessTokenVariable) ? "MIRO_ACCESS_TOKEN" : accessTokenVariable.Trim(),
                RefreshTokenVariable = string.IsNullOrWhiteSpace(refreshTokenVariable) ? "MIRO_REFRESH_TOKEN" : refreshTokenVariable.Trim()
            };
        }

        /***************************************************/
    }
}
