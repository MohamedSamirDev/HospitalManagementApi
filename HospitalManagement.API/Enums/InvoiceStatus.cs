namespace HospitalManagement.API.Enums
{
    public enum InvoiceStatus
    {
        Pending = 0,   // لسه ما دفعتش
        Paid = 1,      // دفع كامل
        Partial = 2,   // دفع جزء
        Cancelled = 3  // ملغية

    }
}
