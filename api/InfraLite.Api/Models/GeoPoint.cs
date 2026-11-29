namespace InfraLite.Api.Models;

/// <summary>One point on the map, in decimal degrees (WGS 84, the same as GPS and Leaflet).</summary>
public class GeoPoint
{
    public double Lat { get; set; }
    public double Lng { get; set; }

    public GeoPoint() { }
    public GeoPoint(double lat, double lng) { Lat = lat; Lng = lng; }
}
