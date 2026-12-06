using System;

struct GeoPoint
{
    public double Latitude;
    public double Longitude;

    public GeoPoint(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    public double DistanceTo(GeoPoint other)
    {
        const double earthRadius = 6371;

        double lat1 = Latitude * Math.PI / 180;
        double lat2 = other.Latitude * Math.PI / 180;
        double deltaLat = (other.Latitude - Latitude) * Math.PI / 180;
        double deltaLon = (other.Longitude - Longitude) * Math.PI / 180;

        double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                   Math.Cos(lat1) * Math.Cos(lat2) *
                   Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return earthRadius * c;
    }
}
