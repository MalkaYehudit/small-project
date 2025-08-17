namespace CallProject.Repositories
{
    using System.Text.Json;

    public class JsonRepository<T> : IJsonRepository<T>
    {
        private readonly string _filePath;
        private readonly List<T> _data;

        public JsonRepository(string filePath)
        {
            _filePath = filePath;
            _data = LoadData();
        }

        private List<T> LoadData()
        {
            var json = File.ReadAllText(_filePath, System.Text.Encoding.UTF8); // <-- שינוי כאן
            return JsonSerializer.Deserialize<List<T>>(json);
        }


        public List<T> GetAll() => _data;
    }

}
