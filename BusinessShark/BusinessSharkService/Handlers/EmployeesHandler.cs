using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessSharkService.Handlers
{
    public class EmployeesHandler(DataContext dataContext)
    {
        public async Task<List<Employees>> LoadAsync(int companyId, DateTime updatedAt)
        {
            var query = from e in dataContext.Employees
                        join d in dataContext.Divisions on e.DivisionId equals d.DivisionId
                        where d.CompanyId == companyId && e.UpdatedAt > updatedAt
                        select e;

            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<bool> UpdateAsync(int employeesId, int totalQuantity, double salary, int trainingDays, double trainingCostPerDay, double skillLevel)
        {
            var employees = await dataContext.Employees.FindAsync(employeesId);
            if (employees == null) return false;

            employees.TotalQuantity = totalQuantity;
            employees.SalaryPerEmployee = salary;
            employees.TrainingDays = trainingDays;
            employees.TrainingCostPerDay = trainingCostPerDay;
            employees.SkillLevel = skillLevel;

            return await dataContext.SaveChangesAsync() > 0;
        }
    }
}
