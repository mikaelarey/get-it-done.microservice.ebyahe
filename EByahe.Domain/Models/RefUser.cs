namespace EByahe.Domain.Models;

public sealed class RefUser
{
  public const int ExternalUserIdMaxLength = 255;
  public const int NameMaxLength = 255;
  public const int EmailMaxLength = 254;
  public const int ProviderMaxLength = 100;
  public const string ManualProvider = "Get It Done";
  public const int RoleMaxLength = 32;
  public const string AdministratorRole = "Administrator";
  public const string PartnerRole = "Partner";
  public const string NormalRole = "Normal";

  public Guid Id { get; set; } = Guid.NewGuid();
  public string ExternalUserId { get; set; } = string.Empty;
  public string FirstName { get; set; } = string.Empty;
  public string LastName { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Provider { get; set; } = ManualProvider;
  public int CodeDecodeUserRole { get; set; } = 1;
  public EByahe.Domain.Models.CodeDecodeUserRole? UserRole { get; set; }
  [System.ComponentModel.DataAnnotations.Schema.NotMapped]
  public string Role { get => EByahe.Domain.Models.CodeDecodeValues.Decode("UserRoles", CodeDecodeUserRole); set => CodeDecodeUserRole = EByahe.Domain.Models.CodeDecodeValues.Code("UserRoles", value); }
  public DateTimeOffset CreatedAtUtc { get; set; }
  public ICollection<PartnerUser> PartnerMemberships { get; set; } = new List<PartnerUser>();
}
