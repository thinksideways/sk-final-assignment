namespace sk_final_assignment.Models;
public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; set; }
}