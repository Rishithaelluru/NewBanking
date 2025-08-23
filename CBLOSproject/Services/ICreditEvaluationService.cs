namespace CBLOSproject.Services

{

    public interface ICreditEvaluationService

    {

        CreditEvaluation EvaluateApplication(int applicationId);

        CreditEvaluation GetEvaluationById(int evaluationId);

        IEnumerable<CreditEvaluation> GetAllEvaluations();

        Task<CreditEvaluation> GetEvaluationByIdAsync(int applicationId);

    }

}
