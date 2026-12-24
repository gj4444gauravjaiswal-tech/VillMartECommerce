namespace MyApp.Domain.Entities
{
    public class CountryEntity
    {
        public int Id { get; set; }
        public string Con_Name { get; set; }
        public ICollection<StateEntity> States { get; set; } = new List<StateEntity>();
    }
}
