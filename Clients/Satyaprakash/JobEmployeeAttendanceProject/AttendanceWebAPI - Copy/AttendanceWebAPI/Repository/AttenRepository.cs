using AttendanceWebAPI.Models;

namespace AttendanceWebAPI.Repository
{
    public class AttenRepository : IAttenRepository
    {
        private readonly CompanyWorkingStandardContext _context;
        public AttenRepository(CompanyWorkingStandardContext context) 
        {
            _context = context;
        }

        //public async Task<Attendance> AddAttendaceRecord(Attendance obj)
        //{

        //}

        //public Task<Attendance> UpdateAttendanceRecord();

        //public Task<Attendance> ViewAttendanceDetails(int userid);

        //public Task<List<Attendance>> GetAttendanceListByUserId();
    }
}
