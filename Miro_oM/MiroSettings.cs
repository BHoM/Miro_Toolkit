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

using BH.oM.Adapter;
using System.ComponentModel;

namespace BH.oM.Adapters.Miro
{
    [Description("Credentials used by the MiroAdapter. The client id and secret identify the Miro app. \n" +
        "The access and refresh tokens are read from, and written back to, user environment variables so they are never stored in a script file.")]
    public class MiroSettings : AdapterSettings
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Client ID of the Miro app, from its App Credentials in the Miro app settings.")]
        public virtual string ClientId { get; set; } = "";

        [Description("Client secret of the Miro app. Required to refresh expired access tokens.")]
        public virtual string ClientSecret { get; set; } = "";

        [Description("Name of the user environment variable holding the current access token.")]
        public virtual string AccessTokenVariable { get; set; } = "MIRO_ACCESS_TOKEN";

        [Description("Name of the user environment variable holding the current refresh token. Updated by the adapter after every refresh.")]
        public virtual string RefreshTokenVariable { get; set; } = "MIRO_REFRESH_TOKEN";

        /***************************************************/
    }
}
