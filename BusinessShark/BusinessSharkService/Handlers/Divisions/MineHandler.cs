using BusinessSharkService.DataAccess;
using BusinessSharkService.DataAccess.Models.Divisions.RawMaterialProducers;
using BusinessSharkService.Handlers.Interfaces;

namespace BusinessSharkService.Handlers.Divisions
{
    public class MineHandler(IWorldContext worldHandler, DataContext dbContext) : DivisionHandler<Mine>(worldHandler, dbContext)
    {
        public override void StartCalculation(Mine division)
        {
        }

        public override void CompleteCalculation(Mine division)
        {
        }

        public override void CalculateCosts(Mine division, int quantityProduced, double qualityProduced)
        {
            throw new NotImplementedException();
        }
    }
}
