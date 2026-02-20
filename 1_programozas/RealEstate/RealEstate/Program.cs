using System.Collections.Specialized;

internal class Program
{
    private static void Main(string[] args)
    {
        StreamReader reader = new StreamReader("realestates.csv");
        List<Ad> ads = new List<Ad>();

        reader.ReadLine();
        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();
            string[] values = line.Split(';');
          
            
            ads.Add(new Ad(int.Parse(values[0]), int.Parse(values[1]), DateTime.Parse(values[2]), values[3], int.Parse(values[4]), bool.Parse(values[5]), int.Parse(values[6]), values[7], values[8], int.Parse(values[9]), Seller elado = new Seller));

        }

        var hatodik = ads.Where(x => x.floors == 1).ToList();
        Console.WriteLine("1. "+hatodik.Average(x => x.area)+"Négyzetméter");
            
    }

    public float DistanceTo(Ad ad1,string kordinata)
    {
        string[] latlong1 = ad1.Latlong.Split(',');
        string[] latlong2 = kordinata.Split(',');
        double lat1 = double.Parse(latlong1[0]);
        double long1 = double.Parse(latlong1[1]);
        double lat2 = double.Parse(latlong2[0]);
        double long2 = double.Parse(latlong2[1]);
        double R = 6371; // Föld sugara km-ben
        double dLat = (lat2 - lat1) * Math.PI / 180;
        double dLong = (long2 - long1) * Math.PI / 180;
        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
            Math.Sin(dLong / 2) * Math.Sin(dLong / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        double distance = R * c; // Távolság km-ben
        return (float)distance;
    }

    public class Category
    {
        public int id;
        public string name;


        public Category(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
    }

    public class Seller
    {
               public int id;
        public string name;
        public string phone;

        public Seller(int id, string name, string phone)
        {
            this.id = id;
            this.name = name;
            this.phone = phone;
        }
    }

    public class Ad
    {
        public int area;
        public int category;
        public DateTime createAt;
        public string description;
        public int floors;
        public bool FreeOfCharge;
        public int id;
        public string ImageUrl;
        public string Latlong;
        public int Rooms;
        public Seller Seller;

        public Ad(int area, int category, DateTime createAt, string description, int floors, bool freeOfCharge, int id, string imageUrl, string latlong, int rooms)
        {
            this.area = area;
            this.category = category;
            this.createAt = createAt;
            this.description = description;
            this.floors = floors;
            FreeOfCharge = freeOfCharge;
            this.id = id;
            ImageUrl = imageUrl;
            Latlong = latlong;
            Rooms = rooms;
        }


    }
}