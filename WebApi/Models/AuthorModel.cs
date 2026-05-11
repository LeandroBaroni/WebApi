using System.Text.Json.Serialization;
using WebApi.Interfaces;

namespace WebApi.Models
{
    public class AuthorModel : BaseModel
    {
        public string Name { get; set; }
        public string Surname { get; set; }

        [JsonIgnore]
        public ICollection<BookModel> books { get; set; }
    }
}
