// See https://aka.ms/new-console-template for more information
using CsvHelper;
using CsvHelper.Configuration;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.Formats.Asn1;
using System.Globalization;
using ScottPlot;


var config = new CsvConfiguration(CultureInfo.InvariantCulture) {
    BadDataFound = null,
    MissingFieldFound = null,
    HeaderValidated = null,
};

var path = "customers.csv";
using var reader = new StreamReader(path);
using var csv = new CsvReader(reader, config);
//Skip the header, so we dont parse the top header line
reader.ReadLine();
List<Point> pointList = new List<Point>();
while (csv.Read()) {
   
    var row = csv.Parser.Record;

    if (row.Length < 3) continue;
    pointList.Add(new Point() {
        X = double.Parse(row[1]),
        Y = double.Parse(row[2])
    });
}
Random rand = new Random();
Console.WriteLine("How many clusters?");
string clusterUserInput = Console.ReadLine() ?? "0";
int.TryParse(clusterUserInput, out int clusterCount);


List<Point> clusterList = new List<Point>();
//Stores cluster lsit before it is reiterated
List<Point> oldClusterList = new List<Point>();
for (int i = 0; i < clusterCount; i++) {
    clusterList.Add(pointList[rand.Next(0, pointList.Count)]);
}
static double GetSquaredDistance(double x1, double x2, double y1, double y2) {

    double dX = x1 - x2;
    double dY = y1 - y2;

    double distance = ((dX * dX) + (dY * dY));
    return distance;
}

//Compare Distances from each point to cluster point
foreach(var point in pointList) {
    double minDistance =   double.MaxValue;
    int closestCluster = 0;

    for (int i = 0; i < clusterCount; i++) {
        double dist = GetSquaredDistance(point.X, clusterList[i].X, point.Y, clusterList[i].Y);

        if(dist < minDistance) {
            closestCluster = i;
            minDistance = dist;
        }
    }

    point.Cluster = closestCluster;

}

//Points must have an assigned cluster to work
void reCluster() {
    double threshold = 0.01;
    bool converged = false;
    while (!converged) {
        oldClusterList = clusterList.Select(c => new Point { X = c.X, Y = c.Y}).ToList();
        for (int i = 0; i < clusterCount; i++) {
            double totalX = 0;
            double totalY = 0;
            int pointsInCluster = 0;
            foreach (var point in pointList) {
                if (point.Cluster == i) {
                    totalX += point.X;
                    totalY += point.Y;
                    pointsInCluster++;
                }
            }
            if(pointsInCluster == 0) {
                //If no point is assigned to clsuter, reinitialize clsuter from empty points
                clusterList[i] = pointList[rand.Next(pointList.Count)];
                continue;
            }
            clusterList[i] = new Point {
                X = (totalX / pointsInCluster),
                Y = (totalY / pointsInCluster)
            };
        }

        //Reassign Cluster points
        foreach (var point in pointList) {
            double minDistance = double.MaxValue;
            int closestCluster = 0;

            for (int i = 0; i < clusterCount; i++) {
                double dist = GetSquaredDistance(point.X, clusterList[i].X, point.Y, clusterList[i].Y);

                if (dist < minDistance) {
                    closestCluster = i;
                    minDistance = dist;
                }
            }

            point.Cluster = closestCluster;

        }

        double totalDistanceMismatch = 0;
        for (int i = 0; i < clusterCount; i++) {
            
            totalDistanceMismatch += GetSquaredDistance(clusterList[i].X, oldClusterList[i].X, clusterList[i].Y, oldClusterList[i].Y);

        }

        if(totalDistanceMismatch < threshold) {
            converged = true;
        }
        //Else continue the loop until old clusters match new clusters
    }

}

void GraphCluster(Point[] dataPoints, Point[] clusterPoints, string horizontalLabel, string verticalLabel) {
    double[] Xs = dataPoints.Select(p => p.X).ToArray();
    double[] Ys = dataPoints.Select(p => p.Y).ToArray();

    double[] clusterXs = clusterPoints.Select(p => p.X).ToArray();
    double[] clusterYs = clusterPoints.Select(p => p.Y).ToArray();
    ScottPlot.Plot dataPlot = new();
    dataPlot.Add.Markers(Xs, Ys, color: ScottPlot.Color.FromColor(System.Drawing.Color.Blue));
    dataPlot.Add.Markers(clusterXs, clusterYs, color: ScottPlot.Color.FromColor(System.Drawing.Color.Red));
    dataPlot.XLabel(horizontalLabel);
    dataPlot.YLabel(verticalLabel);
    dataPlot.Title("Points connected to Cluster Centroids");
    foreach(var point in dataPoints) {
        int clusterNumber = point.Cluster;
        var line = dataPlot.Add.Line(point.X, point.Y, clusterList[clusterNumber].X, clusterList[clusterNumber].Y);
        line.LineWidth = 1;
        line.Color = Colors.Black;
    }
    dataPlot.SavePng("dataPlot.png", 600, 400);
    Console.WriteLine("Graph completed, check files for dataPlot.png");
}

reCluster();
GraphCluster(pointList.ToArray(), clusterList.ToArray(), "AverageSpend", "AverageFrequency");


class Point {
    public double X { get; set; }
    public double Y { get; set; }

    public int Cluster { get; set; }

}













