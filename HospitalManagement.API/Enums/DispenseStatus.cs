namespace HospitalManagement.API.Enums
{
    public enum DispenseStatus
    {
        Pending = 0,    // الوصفة لسه اتصرفتش
        Dispensed = 1,  // اتصرفت بنجاح
        Rejected = 2    // مرفوضة (Stock ناقص أو سبب تاني)

    }
}
