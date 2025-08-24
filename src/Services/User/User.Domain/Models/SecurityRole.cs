using User.Domain.Abstractions;

public sealed class SecurityRole : ValueObject
    {
        public SecurityRoleId Id { get; }
        public string LatinDesc { get; }
        public string LocalDesc { get; }
        public short? Status { get; }
        public string? BoardsAssigned { get; }
        public string? EMRAccess { get; }
        public int? HospitalId { get; }
        public bool RoleDisabled { get; }

        public SecurityRole(
            SecurityRoleId id,
            string latinDesc,
            string localDesc,
            short? status,
            string? boardsAssigned,
            string? emrAccess,
            int? hospitalId,
            bool roleDisabled)
        {
            if (id is null) throw new ArgumentNullException(nameof(id));
            if (string.IsNullOrWhiteSpace(latinDesc)) throw new ArgumentException("Latin description cannot be empty.", nameof(latinDesc));
            if (string.IsNullOrWhiteSpace(localDesc)) throw new ArgumentException("Local description cannot be empty.", nameof(localDesc));

            Id = id;
            LatinDesc = latinDesc.Trim();
            LocalDesc = localDesc.Trim();
            Status = status;
            BoardsAssigned = boardsAssigned;
            EMRAccess = emrAccess;
            HospitalId = hospitalId;
            RoleDisabled = roleDisabled;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Id;
            yield return LatinDesc.ToLowerInvariant();
            yield return LocalDesc.ToLowerInvariant();
            yield return Status;
            yield return BoardsAssigned;
            yield return EMRAccess;
            yield return HospitalId;
            yield return RoleDisabled;
        }

        public override string ToString() => $"{LatinDesc} ({LocalDesc}) - Status: {Status}, Disabled: {RoleDisabled}";
    }

    // Strongly-typed ID (instead of using int directly)
    public sealed class SecurityRoleId : ValueObject
    {
        public int Value { get; }

        public SecurityRoleId(int value)
        {
            if (value <= 0) throw new ArgumentException("SecurityRoleId must be greater than zero.", nameof(value));
            Value = value;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();
    }