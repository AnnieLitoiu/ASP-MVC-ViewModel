namespace ExoViewModel.Models.Formation
{
    public class DetailsViewModel
    {
        public string FormationName { get; set; }
        public int StudentCount { get { return Students.Count(); } }
        public string ReferentName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public IEnumerable<string> Students { get; set; }
    }
}
