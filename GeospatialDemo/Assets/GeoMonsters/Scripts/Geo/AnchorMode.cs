namespace GeoMonsters.Geo
{
    /// <summary>How an object is pinned to a real place with ARCore Geospatial.</summary>
    public enum AnchorMode
    {
        /// <summary>ResolveAnchorOnTerrainAsync: on the ground at that lat/lng (Google's terrain model).</summary>
        Terrain,

        /// <summary>ResolveAnchorOnRooftopAsync: on top of the building at that lat/lng (or the ground if there is none).</summary>
        Rooftop,

        /// <summary>AddAnchor: an exact altitude above the WGS84 ellipsoid (the GPS height system).</summary>
        Wgs84
    }
}
