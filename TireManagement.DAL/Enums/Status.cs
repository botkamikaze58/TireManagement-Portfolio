public enum RecordStatus
{
    Active = 1,

    Inactive = 2
}

public enum InvoiceStatus
{
    Draft = 1,

    Posted = 2,

    Cancelled = 3
}

public enum PaymentMethod
{
    Cash = 1,

    Bank = 2,

    Cheque = 3,

    CreditCard = 4,

    Transfer = 5
}

public enum StockTransactionType
{
    OpeningBalance = 1,

    Purchase = 2,

    PurchaseReturn = 3,

    Sale = 4,

    SaleReturn = 5,

    TransferIn = 6,

    TransferOut = 7,

    AdjustmentIn = 8,

    AdjustmentOut = 9,

    GoodsReceipt = 10
}

public enum StockTransferStatus
{
    Draft = 1,
    Posted = 2,
    Cancelled = 3
}

public enum StockAdjustmentStatus
{
    Draft = 1,
    Posted = 2,
    Cancelled = 3
}

public enum PurchaseInvoiceStatus
{
    Draft = 1,
    Posted = 2,
    Cancelled = 3
}

public enum SupplierTransactionType
{
    PurchaseInvoice = 1,
    Payment = 2,
    PurchaseReturn = 3,
    DebitNote = 4,
    CreditNote = 5,
    OpeningBalance = 6,
    PaymentReversal = 7
}

public enum SupplierPaymentStatus
{
    Draft = 1,
    Posted = 2,
    Cancelled = 3
}

public enum ProductType
{
    Tire = 1,
    Battery = 2,
    SparePart = 3,
    OilFluid = 4,
    ServiceLabor = 5,
    General = 6
}

public enum CustomerType
{
    Individual = 1,
    Workshop = 2,
    CorporateFleet = 3,
    Wholesale = 4
}

public enum SalesInvoiceStatus
{
    Draft = 1,
    Posted = 2,
    Cancelled = 3
}

public enum CustomerTransactionType
{
    SalesInvoice = 1,
    Payment = 2,
    SalesReturn = 3,
    DebitNote = 4,
    CreditNote = 5,
    OpeningBalance = 6,
    PaymentReversal = 7
}

public enum CustomerPaymentStatus
{
    Draft = 1,
    Posted = 2,
    Cancelled = 3
}