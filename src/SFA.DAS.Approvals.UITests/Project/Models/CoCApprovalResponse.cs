using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SFA.DAS.Approvals.UITests.Project.Models
{
    public class CoCApprovalResponse
    {
        [JsonPropertyName("changes")]
        public List<Change> Changes { get; set; } = [];

        [JsonPropertyName("newPrices")]
        public List<object> NewPrices { get; set; } = [];

        [JsonPropertyName("pendingApprovalsExist")]
        public bool PendingApprovalsExist { get; set; }
    }
    public class Change
    {
        [JsonPropertyName("changeType")]
        public string ChangeType { get; set; } = string.Empty;

        [JsonPropertyName("approvalStatus")]
        public string ApprovalStatus { get; set; } = string.Empty;

        [JsonPropertyName("reason")]
        public string? Reason { get; set; }

        [JsonPropertyName("data")]
        public ChangeData Data { get; set; } = new();
    }

    public class ChangeData
    {
        [JsonPropertyName("old")]
        public string Old { get; set; } = string.Empty;

        [JsonPropertyName("new")]
        public string New { get; set; } = string.Empty;
    }
}
