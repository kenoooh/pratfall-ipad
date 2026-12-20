public enum SaveDataLoadResult
{
	Success = 0,
	DataDoesNotExist = 1,
	GenericError = 2,
	OpenFileFailed = 3,
	DeserializationFailed = 4,
	GDKCreateConnectedStorageFailed = 100,
	GDKReadFromStorageFailed = 101,
	Switch2SaveDataNotMounted = 300
}
