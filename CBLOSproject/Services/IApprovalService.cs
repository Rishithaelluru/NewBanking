using CBLOSproject.DTO;
using System.Threading.Tasks;

namespace CBLOSproject.Services
{
    public interface IApprovalService
    {
        Task<bool> ProcessLoanAsync(int applicationId, int approverId, string comments, int creditScore);
        Task<bool> ApproveLoanAsync(ApprovalRequestDto request);
        Task<bool> RejectLoanAsync(int applicationId, int approverId, string comments);
        Task<ApprovalStatusDto> ViewApprovalStatusAsync(int applicationId);
    }
}
