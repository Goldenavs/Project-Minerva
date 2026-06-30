namespace ASI.Basecode.WebApp.Models.Admin
{
    public class ReportKpiCardModel
    {
        public string Label { get; set; }
        public string Value { get; set; }
    }

    public class ReportChartModel
    {
        public string CanvasId { get; set; }
        public string ChartType { get; set; } // "bar", "doughnut", "line"
        public string LabelsJson { get; set; } // Serialized array of labels
        public string DataJson { get; set; }   // Serialized array of data points
        public string Title { get; set; }
    }
}
