namespace GenericDelegate
{
    public interface IBaseService<T>
    {
        List<T> GetAll();
        T GetById(int id);
        void Delete(int id);
        List<T> Search(string text);
    }
}
