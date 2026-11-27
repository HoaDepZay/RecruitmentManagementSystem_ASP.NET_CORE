using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý Job Alerts (Thông báo việc làm tự động).
    /// Xử lý nghiệp vụ UC-C05.
    /// BR-C01: Mỗi ứng viên tối đa 5 job alerts đang hoạt động.
    /// </summary>
    public interface IJobAlertService
    {
        /// <summary>Lấy danh sách tất cả alerts của một ứng viên</summary>
        Task<List<JobAlertDto>> GetAlertsForCandidateAsync(int candidateId);

        /// <summary>
        /// Tạo mới Job Alert.
        /// Validate: tối đa 5 alerts đang active (BR-C01), ít nhất 1 tiêu chí (BR-C03).
        /// </summary>
        Task<ServiceResultDto> CreateAlertAsync(int candidateId, CreateJobAlertDto dto);

        /// <summary>
        /// Bật/tắt trạng thái IsActive của một alert.
        /// Kiểm tra alert thuộc về candidateId để tránh truy cập trái phép.
        /// </summary>
        Task<ServiceResultDto> ToggleAlertAsync(int alertId, int candidateId);

        /// <summary>
        /// Xóa một Job Alert.
        /// Kiểm tra alert thuộc về candidateId.
        /// </summary>
        Task<ServiceResultDto> DeleteAlertAsync(int alertId, int candidateId);

        /// <summary>
        /// Xử lý Job Alerts khi có Job mới được đăng.
        /// Match job với tất cả alerts đang active → tạo Notification cho ứng viên.
        /// Gọi từ JobService sau khi tạo job thành công.
        /// </summary>
        Task ProcessJobAlertsAsync(int jobId);
    }
}
