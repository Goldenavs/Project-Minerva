using System;
using System.Collections.Generic;
using System.Linq;
using ScottPlot;

namespace ASI.Basecode.Services.Utilities
{
    public static class ChartGenerator
    {
        private static byte[] GenerateEmptyPlaceholder(string title, int width, int height)
        {
            var plt = new Plot();
            plt.Title(title);
            var annotation = plt.Add.Annotation("No data available for this period");
            annotation.LabelFontSize = 14;
            annotation.LabelFontColor = Color.FromHex("#94a3b8");
            annotation.LabelBorderColor = Colors.Transparent;
            annotation.LabelBackgroundColor = Colors.Transparent;
            annotation.Alignment = Alignment.MiddleCenter;
            plt.HideGrid();
            plt.Axes.Frameless();
            return plt.GetImageBytes(width, height, ImageFormat.Png);
        }

        public static byte[] GenerateDoughnutChart(string[] labels, double[] values, string title, string[] hexColors, int width = 400, int height = 300)
        {
            if (values == null || values.Length == 0 || values.All(v => v == 0))
                return GenerateEmptyPlaceholder(title, width, height);

            var plt = new Plot();
            
            List<PieSlice> slices = new List<PieSlice>();
            for (int i = 0; i < values.Length; i++)
            {
                var slice = new PieSlice()
                {
                    Value = values[i],
                    Label = labels[i],
                    FillColor = Color.FromHex(hexColors[i % hexColors.Length])
                };
                slices.Add(slice);
            }

            var pie = plt.Add.Pie(slices);
            pie.DonutFraction = 0.5;

            plt.Title(title);
            plt.HideGrid();
            plt.Axes.Frameless();
            plt.HideLegend();

            return plt.GetImageBytes(width, height, ImageFormat.Png);
        }

        public static byte[] GenerateBarChart(string[] labels, double[] values, string title, bool horizontal = false, string hexColor = "#2563eb", int width = 600, int height = 300)
        {
            if (values == null || values.Length == 0)
                return GenerateEmptyPlaceholder(title, width, height);

            var plt = new Plot();

            List<Bar> bars = new List<Bar>();
            for (int i = 0; i < values.Length; i++)
            {
                var bar = new Bar()
                {
                    Position = i,
                    Value = values[i],
                    FillColor = Color.FromHex(hexColor)
                };
                bars.Add(bar);
            }

            var barPlot = plt.Add.Bars(bars);
            
            Tick[] ticks = new Tick[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                string label = labels[i];
                if (label.Length > 15) label = label.Substring(0, 15) + "...";
                ticks[i] = new Tick(i, label);
            }
            plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
            plt.Axes.Bottom.TickLabelStyle.Rotation = -45;
            plt.Axes.Bottom.TickLabelStyle.Alignment = Alignment.MiddleRight;

            plt.Title(title);
            plt.HideGrid();

            return plt.GetImageBytes(width, height, ImageFormat.Png);
        }

        public static byte[] GenerateLineChart(string[] labels, double[] values, string title, string hexColor = "#2563eb", int width = 600, int height = 300)
        {
            if (values == null || values.Length == 0)
                return GenerateEmptyPlaceholder(title, width, height);

            var plt = new Plot();

            double[] xs = Enumerable.Range(0, values.Length).Select(x => (double)x).ToArray();
            var scatter = plt.Add.Scatter(xs, values);
            scatter.Color = Color.FromHex(hexColor);
            scatter.LineWidth = 2;
            scatter.MarkerSize = 5;

            Tick[] ticks = new Tick[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                ticks[i] = new Tick(i, labels[i]);
            }
            plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
            plt.Axes.Bottom.TickLabelStyle.Rotation = -45;
            plt.Axes.Bottom.TickLabelStyle.Alignment = Alignment.MiddleRight;

            plt.Title(title);

            return plt.GetImageBytes(width, height, ImageFormat.Png);
        }
    }
}
