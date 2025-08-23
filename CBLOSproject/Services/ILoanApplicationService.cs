using CBLOSproject.DTO;
using CBLOSproject.Models;

public interface ILoanApplicationService
{
    Task<LoanApplicationResponseDto> SubmitApplicationAsync(LoanApplicationRequestDto request);
    Task<LoanApplicationStatusDto> TrackApplicationStatusAsync(int applicationId);
    Task<LoanApplicationDetailsDto> ViewApplicationDetailsAsync(int applicationId); // ✅ Updated return type
    Task<bool> DeleteApplicationAsync(int applicationId);
    Task<LoanApplicationResponseDto> UpdateApplicationAsync(int applicationId, LoanApplicationRequestDto updatedRequest);
}
