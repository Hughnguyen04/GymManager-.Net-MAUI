using SQLite;

namespace GymManager.Models
{
    public class WorkoutPlan
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int MemberId { get; set; }
        public string MemberName { get; set; }

        public string PlanName { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
    }
}
