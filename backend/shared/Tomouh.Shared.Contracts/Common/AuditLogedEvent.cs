using Tomouh.Shared.Kernel.AuditLogs;
using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Shared.Contracts.Common;

public record AuditLogedEvent(AuditLog Audit) : IIntegrationEvent;
