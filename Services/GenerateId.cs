namespace LibraryManagement.Services
{
    public class GenerateId
    {
        public String idGenerator(String name)
        {

            return Guid.NewGuid().ToString();
        }
    }
}
