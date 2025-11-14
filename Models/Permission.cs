namespace sk_final_assignment.Models;
public class Permission
{
    public int Id { get; set; }
    public string Name { get; set; } // e.g., "CanEditProduct", "CanViewReports"
    public ICollection<RolePermission> RolePermissions { get; set; }
}