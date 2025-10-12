namespace _2_CRUD_ef_std_dept_relation.Repos
{
    public interface IEntityRepo<T>
    {
        List<T> GetAll();
        T Get(int id);
        T Insert(T entity);
        T Update(T entity);
        void Delete(int id);
        int Save();
    }
}
