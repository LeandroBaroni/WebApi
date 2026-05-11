using WebApi.Interfaces;

namespace WebApi.Models
{
    public class BookModel : BaseModel
    {
        public string Title { get; set; }

        public AuthorModel Author { get; set; }
    }
}
