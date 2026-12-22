namespace AI.EHR.Documents.Domain.Enums;

public enum DocumentStatus
{
    Received = 0,
    Ocr = 1,
    Classified = 2,
    Extracted = 3,
    Linked = 4,
    InReview = 5,
    Filed = 6,
    Rejected = 7
}