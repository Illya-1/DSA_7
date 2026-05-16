using ScottPlot;

namespace DSA_7;

public static class Program
{
    public static void Main(string[] args)
    {
        string dir = @"C:\Users\ilyap\RiderProjects\DSA_7\DSA_7\res";
        string filepath = @$"{dir}\res.png";
        
        int[] x = [10, 100, 1000, 10000, 20000];
        //int[] x = [100, 1000];
        int[] y = HashTableTester.Test(x);

        Plot plot = new();
        plot.Axes.Margins(0, 0, 0, 0);
        plot.Add.Scatter(x, y);
        plot.SavePng(filepath, 800, 600);

        for (int i = 0; i < x.Length; i++)
        {
            Console.WriteLine($"x: {x[i]} y: {y[i]}");
        }
    }
}