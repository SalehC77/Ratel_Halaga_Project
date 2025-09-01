namespace Ratel_Api.Entities
{
    public class DashboardStatistics 
    {
        
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalHalaqas { get; set; }
        public int TotalActivities { get; set; }

   
        public List<string> DonutChartLabels { get; set; } = new List<string>();
        public List<int> DonutChartSeries { get; set; } = new List<int>();


        public List<string> LineChartCategories { get; set; } = new List<string>();
        public List<int> LineChartSeriesData { get; set; } = new List<int>();
        public IEnumerable<DonutChartDataItem> StudentMemorizationCategories { get; set; }= new List<DonutChartDataItem>();

        public List<OvercrowdedHalaqa> OvercrowdedHalaqas { get; set; } = new List<OvercrowdedHalaqa>();
        public List<StudentAbsence> MostAbsentStudents { get; set; } = new List<StudentAbsence>();
    }
}
