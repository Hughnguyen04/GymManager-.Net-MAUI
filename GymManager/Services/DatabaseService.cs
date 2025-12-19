using SQLite;
using GymManager.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using Microsoft.Maui.Storage;

namespace GymManager.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _db;

        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "appdb.db");
            _db = new SQLiteAsyncConnection(dbPath);

            // Tạo bảng User và Member nếu chưa tồn tại
            _db.CreateTableAsync<User>().Wait();
            _db.CreateTableAsync<Member>().Wait();
            _db.CreateTableAsync<Payment>().Wait();
            _db.CreateTableAsync<WorkoutPlan>().Wait();


        }

        // --- User ---
        public Task<int> AddUser(User user)
        {
            return _db.InsertAsync(user);
        }

        public Task<User> GetUser(string username, string password)
        {
            return _db.Table<User>()
                .Where(x => x.Username == username && x.Password == password)
                .FirstOrDefaultAsync();
        }

        public Task<User> GetUserByUsername(string username)
        {
            return _db.Table<User>()
                .Where(x => x.Username == username)
                .FirstOrDefaultAsync();
        }

        public Task<List<User>> GetAllUsers()
        {
            // Trả về danh sách tất cả User
            return _db.Table<User>().ToListAsync();
        }

        // --- Member ---
        public Task<int> AddMember(Member member)
        {
            return _db.InsertAsync(member);
        }

        public Task<List<Member>> GetMembers()
        {
            return _db.Table<Member>().ToListAsync();
        }

        // Update User
        public Task<int> UpdateUser(User user)
        {
            return _db.UpdateAsync(user);
        }

        // Delete User
        public Task<int> DeleteUser(User user)
        {
            return _db.DeleteAsync(user);
        }

        // Cập nhật Member
        public Task<int> UpdateMember(Member member)
        {
            return _db.UpdateAsync(member);
        }

        // Xóa Member
        public Task<int> DeleteMember(Member member)
        {
            return _db.DeleteAsync(member);
        }
        public async Task<int> AddPayment(Payment p)
        {
            return await _db.InsertAsync(p);
        }

        public Task<List<Payment>> GetPayments()
        {
            return _db.Table<Payment>().ToListAsync();
        }

        // GET ALL WORKOUT PLANS (JOIN member name)
        public async Task<List<WorkoutPlan>> GetWorkoutPlans()
        {
            var plans = await _db.Table<WorkoutPlan>().ToListAsync();
            var members = await _db.Table<Member>().ToListAsync();

            foreach (var p in plans)
            {
                p.MemberName = members.FirstOrDefault(m => m.Id == p.MemberId)?.Name ?? "Unknown";
            }

            return plans;
        }

      
        // ADD WORKOUT PLAN
        public Task<int> AddWorkoutPlan(WorkoutPlan plan)
        {
            return _db.InsertAsync(plan);
        }


        // DELETE
        public Task<int> DeleteWorkoutPlan(int id)
        {
            return _db.DeleteAsync<WorkoutPlan>(id);
        }


        public Task<int> UpdateWorkoutPlan(WorkoutPlan plan)
        {
            return _db.UpdateAsync(plan);
        }



    }
}
