    using Microsoft.AspNetCore.Mvc;
namespace SimpleLibraryAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static List<Book> _books = new List<Book>
    {
        new Book { Id = 1, Title = "1984", Author = "George Orwell" },
        new Book { Id = 2, Title = "The Hobbit", Author = "J.R.R. Tolkien" }
    };

        [HttpGet] // GET: api/books
        public IEnumerable<Book> GetAll() => _books;

        [HttpPost] // POST: api/books
        public IActionResult Add(Book book)
        {
            _books.Add(book);
            return Ok("Book added successfully!");
        }
        [HttpDelete("{id}")] // ეს ნიშნავს, რომ მისამართში ID უნდა მივუწეროთ, მაგ: api/books/1
        public IActionResult Delete(int id)
        {
            // 1. ვეძებთ წიგნს სიაში ID-ით
            var book = _books.FirstOrDefault(b => b.Id == id);

            // 2. თუ ასეთი ID-ით წიგნი არ არსებობს, ვაბრუნებთ 404 (Not Found)
            if (book == null)
            {
                return NotFound($"წიგნი ID-ით {id} ვერ მოიძებნა!");
            }

            // 3. თუ ვიპოვეთ, ვშლით სიიდან
            _books.Remove(book);

            // 4. ვაბრუნებთ წარმატების პასუხს (200 OK)
            return Ok($"წიგნი '{book.Title}' წარმატებით წაიშალა!");
        }


    }


}
