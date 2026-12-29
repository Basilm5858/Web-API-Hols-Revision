namespace Hotel_Hols.Repos.Interfaces
{
    public interface IGenericRepo<T>
    {
        Task<ICollection<T>> GetAll();
        Task<T?> GetById(int id);
        Task Add(T item);
        void Remove(T item);
        Task Save();
    }
}
