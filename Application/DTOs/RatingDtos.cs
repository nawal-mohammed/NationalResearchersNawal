using System.ComponentModel.DataAnnotations;

namespace NationalResearchers.Application.DTOs;

//رقم الطلب (يربط المقيِّم بالباحث)، ،
//نوع التقييم والمعايير الثلاثة الموجودة في الجدول (سرعة الاستجابة، جودة التعاون، الالتزام ووضوح الإجراءات) 
public class CreateRatingDto
{
    /// <summary>الطلب الذي يربط المستخدم بالباحث. يشترط أن يكون المستخدم صاحب الطلب.</summary>
    [Range(1, int.MaxValue)] public int ResearcherRequestId { get; set; }

    /// <summary>Researcher (تقييم باحث) أو Organization (تقييم جهة).</summary>
    [Required] public string? EvaluationType { get; set; }

    // المعايير الثلاثة الموجودة في جدول WorkEvaluations، كل معيار من 1 إلى 5
    [Range(1, 5)] public int ResponseSpeed { get; set; }
    [Range(1, 5)] public int CooperationQuality { get; set; }
    [Range(1, 5)] public int CommitmentAndProcedureClarity { get; set; }
}

//التعديل يغيّر المعايير فقط؛ لا يمكن تغيير الطلب أو النوع.
public class UpdateRatingDto
{
    [Range(1, 5)] public int ResponseSpeed { get; set; }
    [Range(1, 5)] public int CooperationQuality { get; set; }
    [Range(1, 5)] public int CommitmentAndProcedureClarity { get; set; }
}

public class RatingDto
{
    public int Id { get; set; }
    public int ResearcherRequestId { get; set; }
    public int? RaterUserId { get; set; }  //من نوع int? لأننا نخفيه عن غير صاحب التقييم والمدير (خصوصية
    public string? EvaluationType { get; set; }
    public int? ResponseSpeed { get; set; }
    public int? CooperationQuality { get; set; }
    public int? CommitmentAndProcedureClarity { get; set; }

    /// <summary>متوسط المعايير الثلاثة لهذا التقييم.</summary>
    public decimal Average { get; set; }
    public DateTime EvaluationDate { get; set; }
}

//ملخص لباحث أو جهة: العدد ومتوسط كل معيار والمتوسط العام (متطلب "حساب متوسط التقييمات").
public class RatingSummaryDto
{
    public int TargetId { get; set; }
    public string TargetType { get; set; } = string.Empty;
    public int RatingsCount { get; set; }
    public decimal AverageResponseSpeed { get; set; }
    public decimal AverageCooperationQuality { get; set; }
    public decimal AverageCommitment { get; set; }
    public decimal OverallAverage { get; set; }
}
