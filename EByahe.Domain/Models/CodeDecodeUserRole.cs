namespace EByahe.Domain.Models;

public sealed class CodeDecodeUserRole
{
  public Guid Id { get; set; }
  public int Code { get; set; }
  public string Decode { get; set; } = "";
  public string CreatedBy { get; set; } = "System";
  public DateTimeOffset DateTimeCreated { get; set; }
}
