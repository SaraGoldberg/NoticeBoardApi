// Controllers/NoticesController.cs
using Microsoft.AspNetCore.Mvc;
using NoticeBoardApi.Models.DTOs;
using NoticeBoardApi.Services.Interfaces;

namespace NoticeBoardApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NoticesController : ControllerBase
    {
        private readonly INoticeService _noticeService;

        public NoticesController(INoticeService noticeService)
        {
            _noticeService = noticeService;
        }

        /// <summary>
        /// קבלת כל המודעות הפעילות
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NoticeResponseDto>>> GetNotices(
            [FromQuery] double? lat = null,
            [FromQuery] double? lng = null)
        {
            var notices = await _noticeService.GetActiveNoticesAsync(lat, lng);
            return Ok(notices);
        }

        /// <summary>
        /// קבלת כל המודעות (כולל לא פעילות)
        /// </summary>
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<NoticeResponseDto>>> GetAllNotices(
            [FromQuery] double? lat = null,
            [FromQuery] double? lng = null)
        {
            var notices = await _noticeService.GetAllNoticesAsync(lat, lng);
            return Ok(notices);
        }

        /// <summary>
        /// קבלת מודעה ספציפית לפי ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<NoticeResponseDto>> GetNotice(int id)
        {
            var notice = await _noticeService.GetNoticeByIdAsync(id);
            if (notice == null)
                return NotFound($"Notice with ID {id} not found");

            return Ok(notice);
        }

        /// <summary>
        /// קבלת מודעות לפי קטגוריה
        /// </summary>
        [HttpGet("category/{category}")]
        public async Task<ActionResult<IEnumerable<NoticeResponseDto>>> GetNoticesByCategory(string category)
        {
            var notices = await _noticeService.GetNoticesByCategoryAsync(category);
            return Ok(notices);
        }

        /// <summary>
        /// חיפוש מודעות
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<NoticeResponseDto>>> SearchNotices(
            [FromQuery] string q,
            [FromQuery] double? lat = null,
            [FromQuery] double? lng = null)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest("Search term is required");

            var notices = await _noticeService.SearchNoticesAsync(q, lat, lng);
            return Ok(notices);
        }

        /// <summary>
        /// קבלת מודעות לפי מיקום (ברדיוס מסוים)
        /// </summary>
        [HttpGet("nearby")]
        public async Task<ActionResult<IEnumerable<NoticeResponseDto>>> GetNearbyNotices(
            [FromQuery] double lat,
            [FromQuery] double lng,
            [FromQuery] double radius = 10)
        {
            var notices = await _noticeService.GetNoticesByLocationAsync(lat, lng, radius);
            return Ok(notices);
        }

        /// <summary>
        /// קבלת רשימת קטגוריות
        /// </summary>
        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<string>>> GetCategories()
        {
            var categories = await _noticeService.GetCategoriesAsync();
            return Ok(categories);
        }

        /// <summary>
        /// יצירת מודעה חדשה
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<NoticeResponseDto>> CreateNotice(NoticeCreateDto createDto)
        {
            var notice = await _noticeService.CreateNoticeAsync(createDto);
            return CreatedAtAction(nameof(GetNotice), new { id = notice.Id }, notice);
        }

        /// <summary>
        /// עדכון מודעה קיימת
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<NoticeResponseDto>> UpdateNotice(int id, NoticeUpdateDto updateDto)
        {
            var notice = await _noticeService.UpdateNoticeAsync(id, updateDto);
            if (notice == null)
                return NotFound($"Notice with ID {id} not found");

            return Ok(notice);
        }

        /// <summary>
        /// מחיקת מודעה
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotice(int id)
        {
            var result = await _noticeService.DeleteNoticeAsync(id);
            if (!result)
                return NotFound($"Notice with ID {id} not found");

            return NoContent();
        }
    }
}