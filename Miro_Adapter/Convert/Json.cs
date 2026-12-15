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

using BH.oM.Base;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BH.Adapter.Miro
{
    public static partial class Convert
    {
        /***************************************************/
        /**** Private Methods - Reading JSON            ****/
        /***************************************************/

        // Parses a Miro response with the BHoM Serialiser. A JSON object becomes a CustomObject whose CustomData
        // holds the fields: nested objects are CustomObjects, arrays are lists. Invalid JSON gives null and a recorded error.
        private static CustomObject ParseJson(this string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            return BH.Engine.Serialiser.Convert.FromJson(json) as CustomObject;
        }

        /***************************************************/

        private static object Value(this CustomObject obj, string key)
        {
            object value = null;
            if (obj?.CustomData != null)
                obj.CustomData.TryGetValue(key, out value);
            return value;
        }

        /***************************************************/

        private static CustomObject Child(this CustomObject obj, string key)
        {
            return obj.Value(key) as CustomObject;
        }

        /***************************************************/

        private static string Text(this CustomObject obj, string key, string fallback = "")
        {
            object value = obj.Value(key);
            return value == null ? fallback : System.Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        /***************************************************/

        // The Serialiser returns whole numbers as int or long and others as double.
        private static double Number(this CustomObject obj, string key, double fallback)
        {
            object value = obj.Value(key);
            if (value is double || value is int || value is long || value is float || value is decimal)
                return System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
            return fallback;
        }

        /***************************************************/

        // Miro documents two formats, "2022-03-30T17:26:50.000Z" and "2022-03-30 17:26:50+00:00". Both are read as UTC.
        // A missing or unreadable date gives the default DateTime, meaning not set.
        private static DateTime Date(this CustomObject obj, string key)
        {
            object value = obj.Value(key);
            if (value is DateTime)
                return ((DateTime)value).ToUniversalTime();

            DateTime date;
            bool parsed = DateTime.TryParse(value as string, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out date);
            return parsed ? date : default(DateTime);
        }

        /***************************************************/
        /**** Private Methods - Writing JSON            ****/
        /***************************************************/

        // Writes a request body as plain JSON. The BHoM Serialiser is not used for writing because it adds
        // BHoM type information ("_t", "_bhomVersion") that the Miro API does not expect.
        // Supported values: string, bool, int, long, double, null and nested Dictionary<string, object>.
        private static string ToJsonText(this Dictionary<string, object> body)
        {
            return "{" + string.Join(",", body.Select(kvp => JsonString(kvp.Key) + ":" + JsonValue(kvp.Value))) + "}";
        }

        /***************************************************/

        private static string JsonValue(object value)
        {
            if (value == null)
                return "null";

            if (value is string)
                return JsonString((string)value);

            if (value is bool)
                return (bool)value ? "true" : "false";

            if (value is int || value is long)
                return System.Convert.ToString(value, CultureInfo.InvariantCulture);

            if (value is double)
            {
                double number = (double)value;
                if (double.IsNaN(number) || double.IsInfinity(number))
                {
                    BH.Engine.Base.Compute.RecordWarning("A value that is not a finite number was sent to Miro as null.");
                    return "null";
                }
                return number.ToString("R", CultureInfo.InvariantCulture);
            }

            Dictionary<string, object> nested = value as Dictionary<string, object>;
            if (nested != null)
                return nested.ToJsonText();

            BH.Engine.Base.Compute.RecordError($"A value of type {value.GetType().Name} cannot be written to a Miro request.");
            return "null";
        }

        /***************************************************/

        private static string JsonString(string text)
        {
            StringBuilder builder = new StringBuilder("\"");
            foreach (char c in text)
            {
                switch (c)
                {
                    case '"': builder.Append("\\\""); break;
                    case '\\': builder.Append("\\\\"); break;
                    case '\b': builder.Append("\\b"); break;
                    case '\f': builder.Append("\\f"); break;
                    case '\n': builder.Append("\\n"); break;
                    case '\r': builder.Append("\\r"); break;
                    case '\t': builder.Append("\\t"); break;
                    default:
                        if (c < ' ')
                            builder.Append("\\u").Append(((int)c).ToString("x4"));
                        else
                            builder.Append(c);
                        break;
                }
            }
            return builder.Append('"').ToString();
        }

        /***************************************************/
    }
}
