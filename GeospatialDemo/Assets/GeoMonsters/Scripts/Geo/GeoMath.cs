using System;
using UnityEngine;

namespace GeoMonsters.Geo
{
    /// <summary>A latitude/longitude pair in degrees (WGS84).</summary>
    [Serializable]
    public struct GeoCoordinate
    {
        public double Latitude;
        public double Longitude;

        public GeoCoordinate(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }

        public override string ToString() => $"{Latitude:F6}, {Longitude:F6}";
    }

    /// <summary>Small helpers for distances, bearings and Web Mercator map tiles.</summary>
    public static class GeoMath
    {
        public const double EarthRadiusMeters = 6371000.0;

        /// <summary>Great-circle distance in meters (haversine formula).</summary>
        public static double DistanceMeters(GeoCoordinate a, GeoCoordinate b)
        {
            double lat1 = a.Latitude * Mathf.Deg2Rad;
            double lat2 = b.Latitude * Mathf.Deg2Rad;
            double dLat = lat2 - lat1;
            double dLng = (b.Longitude - a.Longitude) * Mathf.Deg2Rad;
            double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1) * Math.Cos(lat2) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            return 2 * EarthRadiusMeters * Math.Asin(Math.Min(1.0, Math.Sqrt(h)));
        }

        /// <summary>Compass bearing from a to b in degrees (0 = north, 90 = east).</summary>
        public static double BearingDegrees(GeoCoordinate a, GeoCoordinate b)
        {
            double lat1 = a.Latitude * Mathf.Deg2Rad;
            double lat2 = b.Latitude * Mathf.Deg2Rad;
            double dLng = (b.Longitude - a.Longitude) * Mathf.Deg2Rad;
            double y = Math.Sin(dLng) * Math.Cos(lat2);
            double x = Math.Cos(lat1) * Math.Sin(lat2) - Math.Sin(lat1) * Math.Cos(lat2) * Math.Cos(dLng);
            return (Math.Atan2(y, x) * Mathf.Rad2Deg + 360.0) % 360.0;
        }

        /// <summary>Moves a coordinate by a distance in meters along a compass bearing.</summary>
        public static GeoCoordinate Offset(GeoCoordinate origin, double bearingDegrees, double distanceMeters)
        {
            double angular = distanceMeters / EarthRadiusMeters;
            double bearing = bearingDegrees * Mathf.Deg2Rad;
            double lat1 = origin.Latitude * Mathf.Deg2Rad;
            double lng1 = origin.Longitude * Mathf.Deg2Rad;
            double lat2 = Math.Asin(Math.Sin(lat1) * Math.Cos(angular) +
                                    Math.Cos(lat1) * Math.Sin(angular) * Math.Cos(bearing));
            double lng2 = lng1 + Math.Atan2(Math.Sin(bearing) * Math.Sin(angular) * Math.Cos(lat1),
                                            Math.Cos(angular) - Math.Sin(lat1) * Math.Sin(lat2));
            return new GeoCoordinate(lat2 * Mathf.Rad2Deg, lng2 * Mathf.Rad2Deg);
        }

        /// <summary>Global Web Mercator pixel position at a zoom level (256 px tiles, like OSM).</summary>
        public static Vector2d LatLngToWorldPixel(GeoCoordinate c, int zoom)
        {
            double scale = 256.0 * Math.Pow(2, zoom);
            double x = (c.Longitude + 180.0) / 360.0 * scale;
            double latRad = c.Latitude * Mathf.Deg2Rad;
            double y = (1.0 - Math.Log(Math.Tan(latRad) + 1.0 / Math.Cos(latRad)) / Math.PI) / 2.0 * scale;
            return new Vector2d(x, y);
        }
    }

    /// <summary>A double-precision 2D vector (float is not precise enough for global pixels).</summary>
    public struct Vector2d
    {
        public double x;
        public double y;

        public Vector2d(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
    }
}
