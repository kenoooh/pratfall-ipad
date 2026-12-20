public enum SaveDataDeleteResult
{
	Success = 0,
	NoData = 1,
	GenericError = 2,
	UserNotSignedIn = 3,
	GDKCreateConnectedStorageFailed = 100,
	GDKDeleteFromStorageFailed = 101,
	Switch2SaveDataNotMounted = 300
}
