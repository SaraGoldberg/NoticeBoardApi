using AutoMapper;
using NoticeBoardApi.Models;
using NoticeBoardApi.Models.DTOs;
using NoticeBoardApi.Services.Interfaces;

namespace NoticeBoardApi.Services
{
    public class NoticeService : INoticeService
    {
        private readonly IJsonStorageService<Notice> _storage;
        private readonly IMapper _mapper;

        public NoticeService(IJsonStorageService<Notice> storage, IMapper mapper)
        {
            _storage = storage;
            _mapper = mapper;
        }

        public async Task<IEnumerable<NoticeResponseDto>> GetAllNoticesAsync(double? userLat = null, double? userLng = null)
        {
            var notices = await _storage.ReadAllAsync();
            var sortedNotices = notices
                .OrderByDescending(n => n.Priority)
                .ThenByDescending(n => n.CreatedAt);

            return MapNoticesWithDistance(sortedNotices, userLat, userLng);
        }

        public async Task<IEnumerable<NoticeResponseDto>> GetActiveNoticesAsync(double? userLat = null, double? userLng = null)
        {
            var notices = await _storage.ReadAllAsync();
            var activeNotices = notices
                .Where(n => n.IsActive && (!n.ExpiryDate.HasValue || n.ExpiryDate > DateTime.UtcNow))
                .OrderByDescending(n => n.Priority)
                .ThenByDescending(n => n.CreatedAt);

            return MapNoticesWithDistance(activeNotices, userLat, userLng);
        }

        public async Task<NoticeResponseDto?> GetNoticeByIdAsync(int id)
        {
            var notice = await _storage.GetByIdAsync(id, n => n.Id);
            return notice == null ? null : _mapper.Map<NoticeResponseDto>(notice);
        }

        public async Task<IEnumerable<NoticeResponseDto>> GetNoticesByCategoryAsync(string category)
        {
            var notices = await _storage.ReadAllAsync();
            var filteredNotices = notices
                .Where(n => n.Category?.Equals(category, StringComparison.OrdinalIgnoreCase) == true && n.IsActive)
                .OrderByDescending(n => n.CreatedAt);

            return _mapper.Map<IEnumerable<NoticeResponseDto>>(filteredNotices);
        }

        public async Task<IEnumerable<NoticeResponseDto>> SearchNoticesAsync(string searchTerm, double? userLat = null, double? userLng = null)
        {
            var notices = await _storage.ReadAllAsync();
            var searchResults = notices
                .Where(n => n.IsActive &&
                           (n.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                            n.Content.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                            (n.Category?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true)))
                .OrderByDescending(n => n.Priority)
                .ThenByDescending(n => n.CreatedAt);

            return MapNoticesWithDistance(searchResults, userLat, userLng);
        }

        public async Task<IEnumerable<NoticeResponseDto>> GetNoticesByLocationAsync(double lat, double lng, double radiusKm)
        {
            var notices = await _storage.ReadAllAsync();
            var nearbyNotices = notices
                .Where(n => n.IsActive && n.Location != null)
                .Where(n => CalculateDistance(lat, lng, n.Location!.Latitude, n.Location.Longitude) <= radiusKm)
                .OrderBy(n => CalculateDistance(lat, lng, n.Location!.Latitude, n.Location.Longitude))
                .ThenByDescending(n => n.Priority);

            return MapNoticesWithDistance(nearbyNotices, lat, lng);
        }

        public async Task<NoticeResponseDto> CreateNoticeAsync(NoticeCreateDto createDto)
        {
            var notice = _mapper.Map<Notice>(createDto);
            var createdNotice = await _storage.AddAsync(notice, n => n.Id, (n, id) => n.Id = id);
            return _mapper.Map<NoticeResponseDto>(createdNotice);
        }

        public async Task<NoticeResponseDto?> UpdateNoticeAsync(int id, NoticeUpdateDto updateDto)
        {
            var existingNotice = await _storage.GetByIdAsync(id, n => n.Id);
            if (existingNotice == null) return null;

            _mapper.Map(updateDto, existingNotice);
            existingNotice.UpdatedAt = DateTime.UtcNow;

            var success = await _storage.UpdateAsync(id, existingNotice, n => n.Id);
            return success ? _mapper.Map<NoticeResponseDto>(existingNotice) : null;
        }

        public async Task<bool> DeleteNoticeAsync(int id)
        {
            return await _storage.DeleteAsync(id, n => n.Id);
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            var notices = await _storage.ReadAllAsync();
            return notices
                .Where(n => !string.IsNullOrEmpty(n.Category))
                .Select(n => n.Category!)
                .Distinct()
                .OrderBy(c => c);
        }

        private IEnumerable<NoticeResponseDto> MapNoticesWithDistance(IEnumerable<Notice> notices, double? userLat, double? userLng)
        {
            var responseDtos = _mapper.Map<IEnumerable<NoticeResponseDto>>(notices);

            if (userLat.HasValue && userLng.HasValue)
            {
                foreach (var dto in responseDtos)
                {
                    if (dto.Location != null)
                    {
                        dto.DistanceFromUser = CalculateDistance(
                            userLat.Value, userLng.Value,
                            dto.Location.Latitude, dto.Location.Longitude);
                    }
                }
            }

            return responseDtos;
        }

        private static double CalculateDistance(double lat1, double lng1, double lat2, double lng2)
        {
            // חישוב מרחק בנוסחת Haversine
            const double R = 6371; // רדיוס כדור הארץ בק"מ

            var dLat = ToRadians(lat2 - lat1);
            var dLng = ToRadians(lng2 - lng1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }
    }
}