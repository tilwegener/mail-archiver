namespace MailArchiver.Models.ViewModels;

public sealed record Microsoft365InstanceViewModel(
    string TenantId,
    int MailboxCount,
    int EnabledMailboxCount,
    int? ManagementAccountId);
