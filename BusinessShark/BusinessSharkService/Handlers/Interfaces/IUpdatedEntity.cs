namespace BusinessSharkService.Handlers.Interfaces
{
    public interface IUpdatedEntity
    {
        Task<Tuple<string, DateTime>> GetLastUpdatedDateAsync();
    }
}
