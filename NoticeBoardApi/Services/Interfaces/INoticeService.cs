using NoticeBoardApi.Models.DTOs;

namespace NoticeBoardApi.Services.Interfaces
{
    public interface INoticeService
    {
        Task<IEnumerable<NoticeResponseDto>> GetAllNoticesAsync(double? userLat = null, double? userLng = null);
        Task<IEnumerable<NoticeResponseDto>> GetActiveNoticesAsync(double? userLat = null, double? userLng = null);
        Task<NoticeResponseDto?> GetNoticeByIdAsync(int id);
        Task<IEnumerable<NoticeResponseDto>> GetNoticesByCategoryAsync(string category);
        Task<IEnumerable<NoticeResponseDto>> SearchNoticesAsync(string searchTerm, double? userLat = null, double? userLng = null);
        Task<IEnumerable<NoticeResponseDto>> GetNoticesByLocationAsync(double lat, double lng, double radiusKm);
        Task<NoticeResponseDto> CreateNoticeAsync(NoticeCreateDto createDto);
        Task<NoticeResponseDto?> UpdateNoticeAsync(int id, NoticeUpdateDto updateDto);
        Task<bool> DeleteNoticeAsync(int id);
        Task<IEnumerable<string>> GetCategoriesAsync();
    }
}
