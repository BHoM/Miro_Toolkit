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
using BH.oM.Base;
using BH.oM.Geometry;
using System.Collections.Generic;

namespace BH.Adapter.Miro
{
    // Miro's canvas has y pointing down the screen and rotation in degrees, clockwise on screen.
    // The BHoM follows Rhino: y points up in the Top view, and rotation is in radians, anticlockwise positive.
    // Flipping y reverses the direction of rotation, so a Miro angle is negated as well as converted.
    // Angles are converted with the Localisation_Toolkit (BH.Engine.Units).
    public static partial class Convert
    {
        /***************************************************/
        /**** Public Methods - FromMiro                 ****/
        /***************************************************/

        // Miro measures an item inside a frame from the frame's top-left corner. Moves such an item to its position on the board.
        // y is already flipped, so it is 0 at the top edge of the frame and negative below it. Miro frames are never rotated.
        public static void MoveFromFrameToBoard(this MiroItem item, MiroFrame frame)
        {
            item.Position = new Point
            {
                X = frame.Position.X - frame.Width / 2 + item.Position.X,
                Y = frame.Position.Y + frame.Height / 2 + item.Position.Y,
                Z = 0
            };
        }

        /***************************************************/
        /**** Private Methods - ToMiro                  ****/
        /***************************************************/

        private static Dictionary<string, object> PositionToMiro(this Point position)
        {
            return new Dictionary<string, object>
            {
                ["x"] = position?.X ?? 0,
                ["y"] = FlipY(position?.Y ?? 0),
                ["origin"] = "center"
            };
        }

        /***************************************************/

        // Width and height are sent only when positive, so Miro sizes the item otherwise.
        private static Dictionary<string, object> GeometryToMiro(this MiroItem item, bool includeHeight, bool includeRotation)
        {
            Dictionary<string, object> geometry = new Dictionary<string, object>();

            if (item.Width > 0)
                geometry["width"] = item.Width;

            if (includeHeight && item.Height > 0)
                geometry["height"] = item.Height;

            if (includeRotation)
                geometry["rotation"] = RotationToMiro(item.Rotation);

            return geometry;
        }

        /***************************************************/

        // Radians anticlockwise (y up) to degrees clockwise (y down), in the range 0 to 360.
        private static double RotationToMiro(double radians)
        {
            double degrees = BH.Engine.Units.Convert.ToDegree(radians) % 360;
            if (degrees < 0)
                degrees += 360;

            return (360 - degrees) % 360;
        }

        /***************************************************/
        /**** Private Methods - FromMiro                ****/
        /***************************************************/

        private static Point PositionFromMiro(this CustomObject position)
        {
            return new Point
            {
                X = position.Number("x", 0),
                Y = FlipY(position.Number("y", 0)),
                Z = 0
            };
        }

        /***************************************************/

        // Degrees clockwise (y down) to radians anticlockwise (y up), in the range 0 to 2 pi.
        private static double RotationFromMiro(double degrees)
        {
            degrees = degrees % 360;
            if (degrees < 0)
                degrees += 360;

            return BH.Engine.Units.Convert.FromDegree((360 - degrees) % 360);
        }

        /***************************************************/
        /**** Private Methods - Both ways               ****/
        /***************************************************/

        // Written so that 0 stays 0 rather than becoming -0.
        private static double FlipY(double y)
        {
            return y == 0 ? 0 : -y;
        }

        /***************************************************/
    }
}
