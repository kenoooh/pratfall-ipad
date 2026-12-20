namespace Epic.OnlineServices.Logging;

internal struct LogMessageInternal : IGettable<LogMessage>
{
	private nint m_Category;

	private nint m_Message;

	private LogLevel m_Level;

	public void Get(out LogMessage other)
	{
		other = default(LogMessage);
		Helper.Get(m_Category, out Utf8String CategoryPublic);
		other.Category = CategoryPublic;
		Helper.Get(m_Message, out Utf8String MessagePublic);
		other.Message = MessagePublic;
		other.Level = m_Level;
	}
}
