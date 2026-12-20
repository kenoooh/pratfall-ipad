public struct JobHandle(uint id)
{
	public static JobHandle Invalid => new JobHandle(0u);

	public uint Id { get; init; } = id;

	public bool IsValid()
	{
		return Id != 0;
	}

	public bool IsInQueue()
	{
		return JobManager.Instance.IsInQueue(this);
	}

	private bool Equals(JobHandle other)
	{
		return Id == other.Id;
	}

	public override bool Equals(object obj)
	{
		if (obj is JobHandle other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public static bool operator ==(JobHandle left, JobHandle right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(JobHandle left, JobHandle right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		if (!IsValid())
		{
			return "JobHandle(Invalid)";
		}
		return $"JobHandle({Id})";
	}
}
