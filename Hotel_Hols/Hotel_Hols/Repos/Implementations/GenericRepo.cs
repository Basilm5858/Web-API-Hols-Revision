using Hotel_Hols.Data;
using Hotel_Hols.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Hols.Repos.Implementations
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly My_app_context _context;
        public GenericRepo(My_app_context context)
        {
            _context = context;
        }

        public async Task Add(T item)
        {
            await _context.Set<T>().AddAsync(item);
        }

        public async Task<ICollection<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T?> GetById(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public void Remove(T item)
        {
            _context.Set<T>().Remove(item);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
