using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Personal_Bookmark_Manager.Data;
using Personal_Bookmark_Manager.Model;
using System.Numerics;

namespace Personal_Bookmark_Manager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookmarkController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookmarkController(AppDbContext context)
        {
            _context=context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bookmark>>> GetAll()
        {
            return await _context.Bookmarks.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Bookmark>>  GetById(int id)
        {
            var bookmark=await _context.Bookmarks.FindAsync(id);
            if(bookmark == null) 
                return NotFound();
            return Ok(bookmark);    
        }
        [HttpPost]
        public async Task<ActionResult<Bookmark>> PostBook(Bookmark bookmark)
        {
            if(bookmark.Url == null)
                return BadRequest();
            _context.Bookmarks.Add(bookmark);
            await _context.SaveChangesAsync();
            return Ok(bookmark);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Bookmark>> PutBook(int id,Bookmark bookmark)
        {
            if (id != bookmark.Id)
            {
                return BadRequest("Id Not Found in the database");
            }
            var updatedbook = await _context.Bookmarks.FindAsync(id);
            if (updatedbook == null)
                return NotFound();
            updatedbook.Title = bookmark.Title;
            updatedbook.Url = bookmark.Url;
            updatedbook.Category = bookmark.Category;
            await _context.SaveChangesAsync(); 
            return Ok(updatedbook);
        }


        [HttpDelete]
        public async Task<ActionResult<Bookmark>> DeleteBook(int id)
        {
            var bookmark = await _context.Bookmarks.FindAsync(id);
            if (bookmark == null)
                return NotFound();
            _context.Bookmarks.Remove(bookmark);
            await _context.SaveChangesAsync();
            return Ok(bookmark);
        }
        
        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<Bookmark>>> SearchBook([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest("this cannot be empty");
            }
            var bookmark = await _context.Bookmarks.Where(e => e.Title.Contains(title)).ToListAsync();
            if (bookmark == null)
            {
                return NotFound();
            }
            return Ok(bookmark);
        }
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Bookmark>>> filterBook([FromQuery] string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return BadRequest("this cannot be empty");
            }
            var bookmark = await _context.Bookmarks.Where(e => e.Title.Contains(category)).ToListAsync();
            if (bookmark == null)
            {
                return NotFound();
            }
            return Ok(bookmark);
        }
    }
}
