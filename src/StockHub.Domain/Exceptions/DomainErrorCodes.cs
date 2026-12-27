namespace StockHub.Domain.Exceptions;

public static class DomainErrorCodes
{
    // Inventory errors
    public const string InsufficientInventory =
        "INVENTORY_INSUFFICIENT";

    // Receipt errors
    public const string DuplicateReceiptProduct =
        "RECEIPT_DUPLICATE_PRODUCT";

    public const string EmptyReceipt =
        "RECEIPT_EMPTY";

    public const string ReceiptNotDraft =
        "RECEIPT_NOT_DRAFT";

    public const string ReceiptNotPending =
        "RECEIPT_NOT_PENDING";

    public const string ReceiptProductNotFound =
        "RECEIPT_PRODUCT_NOT_FOUND";

    // ApprovalToken errors
    public const string ApprovalTokenWrongAccountant =
        "APPROVAL_TOKEN_WRONG_ACCOUNTANT";

    public const string ApprovalTokenAlreadyUsed =
        "APPROVAL_TOKEN_ALREADY_USED";

    public const string ApprovalTokenExpired =
        "APPROVAL_TOKEN_EXPIRED";

    public const string ApprovalTokenInvalidUsageTime =
        "APPROVAL_TOKEN_INVALID_USAGE_TIME";
}