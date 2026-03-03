using System;
using System.Linq;

namespace PackageSorter
{
    /// <summary>
    /// Provides functionality to sort packages into different stacks based on their dimensions and mass.
    /// </summary>
    public class PackageSorter
    {
        private const double VOLUME_THRESHOLD = 1_000_000; // cm³
        private const double DIMENSION_THRESHOLD = 150;     // cm
        private const double MASS_THRESHOLD = 20;           // kg

        /// <summary>
        /// Determines which stack a package should be sorted into.
        /// </summary>
        /// <param name="width">Width of the package in cm</param>
        /// <param name="height">Height of the package in cm</param>
        /// <param name="length">Length of the package in cm</param>
        /// <param name="mass">Mass of the package in kg</param>
        /// <returns>One of "STANDARD", "SPECIAL", or "REJECTED"</returns>
        public static string Sort(double width, double height, double length, double mass)
        {
            bool isBulky = IsBulky(width, height, length);
            bool isHeavy = IsHeavy(mass);

            if (isBulky && isHeavy)
            {
                return "REJECTED";
            }
            else if (isBulky || isHeavy)
            {
                return "SPECIAL";
            }
            else
            {
                return "STANDARD";
            }
        }

        /// <summary>
        /// Determines if a package is bulky based on volume or dimensions.
        /// </summary>
        private static bool IsBulky(double width, double height, double length)
        {
            double volume = width * height * length;
            bool volumeExceedsThreshold = volume >= VOLUME_THRESHOLD;
            bool anyDimensionExceedsThreshold = new[] { width, height, length }.Any(d => d >= DIMENSION_THRESHOLD);

            return volumeExceedsThreshold || anyDimensionExceedsThreshold;
        }

        /// <summary>
        /// Determines if a package is heavy based on mass.
        /// </summary>
        private static bool IsHeavy(double mass)
        {
            return mass >= MASS_THRESHOLD;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Example usage
            Console.WriteLine("Package Sorter Demo");
            Console.WriteLine("===================\n");

            RunExample(100, 100, 100, 15, "Small standard package");
            RunExample(200, 50, 50, 10, "Bulky by dimension");
            RunExample(100, 100, 100, 25, "Heavy only");
            RunExample(200, 100, 100, 30, "Both bulky and heavy");
            RunExample(101, 101, 98, 19, "Bulky by volume");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void RunExample(double width, double height, double length, double mass, string description)
        {
            string result = PackageSorter.Sort(width, height, length, mass);
            Console.WriteLine($"{description}:");
            Console.WriteLine($"  Dimensions: {width} x {height} x {length} cm, Mass: {mass} kg");
            Console.WriteLine($"  Result: {result}\n");
        }
    }
}
